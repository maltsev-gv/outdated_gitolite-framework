package resto.licensing;

import com.google.common.collect.Lists;
import org.apache.commons.io.IOUtils;
import org.apache.log4j.Logger;

import java.io.IOException;
import java.io.StringWriter;
import java.math.BigInteger;
import java.net.Inet4Address;
import java.net.InetAddress;
import java.net.NetworkInterface;
import java.net.SocketException;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Enumeration;
import java.util.List;

public class HardwareIdHelper {
    private static final MessageDigest DIGEST;
    private static final Logger LOG;
    private static final List<String> MAC_ADDRESSES = Lists.newArrayList();

    public enum HardwareValue {
        BASEBOARD(getPropertyFromCmd("wmic", "baseboard", "get", "serialnumber")),
        CPU(getPropertyFromCmd("wmic", "cpu", "get", "processorid")),
        BIOS(getPropertyFromCmd("wmic", "bios", "get", "serialnumber"));

        private String value;

        HardwareValue(String value) {
            this.value = value;
        }

        public String getValue() {
            return value;
        }
    }

    static {
        //Нельзя гарантировать, что LOG4J будет доступен, т.к. этот класс используется в LicenseGenerator
        //и может запускаться без лишних зависимостей

        Logger logger;
        try {
            Class.forName("org.apache.log4j.Logger");
            logger = Logger.getLogger(HardwareIdHelper.class);
        } catch (ClassNotFoundException e) {
            //noinspection UseOfSystemOutOrSystemErr
            System.out.printf("Log4J not found, will print log info to console. %s", e);
            logger = null;
        }
        LOG = logger;

        for (HardwareValue value : HardwareValue.values()) {
            log("%s = %s", value.name(), value.getValue());
        }
    }

    static {
        try {
            DIGEST = MessageDigest.getInstance("MD5");
        } catch (NoSuchAlgorithmException e) {
            throw new RuntimeException("Can't initilaize MD5 algorithm", e);
        }
    }

    public static List<String> getAvailableIds() {
        List<String> macAddresses = getAvailableMacAddresses();
        if (macAddresses.isEmpty()) {
            log("No mac addresses found or not enough permissions");
        }
        List<String> r = new ArrayList<String>();
        for (String macAddress : macAddresses) {
            r.add(hardwareIdFromMacAddress(macAddress));
        }
        return r;
    }

    private static boolean hasAtLeastOneIPv4Address(NetworkInterface networkInterface) {
        Enumeration<InetAddress> addresses = networkInterface.getInetAddresses();
        while (addresses.hasMoreElements()) {
            InetAddress address = addresses.nextElement();
            if (address instanceof Inet4Address) {
                return true;
            }
        }
        return false;
    }

    public static List<String> getAvailableMacAddresses() {
        //Определяем MAC адреса только один раз
        synchronized (MAC_ADDRESSES) {
            if (!MAC_ADDRESSES.isEmpty()) {
                return MAC_ADDRESSES;
            }
            try {
                Enumeration<NetworkInterface> enumeration = NetworkInterface.getNetworkInterfaces();
                while (enumeration.hasMoreElements()) {
                    NetworkInterface networkInterface = enumeration.nextElement();

                    log("Acquiring address for '%s'", networkInterface.getDisplayName());

                    // Сетевой интерфейс не должен быть локальной петлей
                    if (networkInterface.isLoopback()) {
                        log("Is loopback. Skipped.");
                        continue;
                    }

                    // .. не должен быть виртуальным
                    if (networkInterface.isVirtual()) {
                        log("Is virtual. Skipped.");
                        continue;
                    }

                    // .. должен содержать как минимум 1 адрес формата IPv4 (таким образом отсекаются скрытые
                    // служебные интерфейсы для IPv6)
                    if (!hasAtLeastOneIPv4Address(networkInterface)) {
                        log("No IPv4 addresses found. Skipped.");
                        continue;
                    }

                    byte[] val = networkInterface.getHardwareAddress();
                    if (val != null && val.length > 0) {
                        String mac = formatMacAddress(val);
                        MAC_ADDRESSES.add(mac);

                        log("Address '%s' obtained for '%s'", mac, networkInterface.getDisplayName());
                    } else {
                        log("Address not available for '%s'", networkInterface.getDisplayName());
                    }
                }
                return MAC_ADDRESSES.isEmpty() ? Collections.<String>emptyList() : MAC_ADDRESSES;
            } catch (SocketException e) {
                throw new RuntimeException("Can't get mac-adress", e);
            }
        }
    }

    private static String formatMacAddress(byte[] val) {
        StringBuilder buf = new StringBuilder();
        for (byte b : val) {
            buf.append('-');
            buf.append(Integer.toHexString((b & 0xF0) >> 4).toUpperCase());
            buf.append(Integer.toHexString(b & 0x0F).toUpperCase());
        }
        String mac = buf.substring(1);
        return mac;
    }

    @SuppressWarnings({"UseOfSystemOutOrSystemErr"})
    private static void log(String format, Object... args) {
        if (LOG == null) {
            System.out.printf(format, args);
            System.out.println();
        } else {
            if (LOG.isInfoEnabled()) {
                LOG.info(String.format(format, args));
            }
        }
    }

    public static String hardwareIdFromMacAddress(String mac) {
        BigInteger macInteger = new BigInteger(mac.replace("-", ""), 16);
        StringBuilder sb = new StringBuilder(macInteger.toString());
        sb.append(HardwareValue.BASEBOARD.getValue());
        sb.append(HardwareValue.CPU.getValue());
        sb.append(HardwareValue.BIOS.getValue());

        return new BigInteger(1, doHash(sb.toString().getBytes())).toString();
    }

    public static String getHardwareIdByIpAddress(InetAddress address) {
        String mac = "00-00-00-00-00-00";
        try {
            NetworkInterface networkInterface = NetworkInterface.getByInetAddress(address);
            byte[] val = networkInterface.getHardwareAddress();
            if (val != null && val.length > 0) {
                mac = formatMacAddress(val);
            }
        } catch (Throwable e) {
            throw new RuntimeException("Can't get mac-address", e);
        }
        return hardwareIdFromMacAddress(mac);
    }

    private static synchronized byte[] doHash(byte[] bytes) {
        DIGEST.reset();
        return DIGEST.digest(bytes);
    }

    public static String getPropertyFromCmd(String... args) {
        // wmic command for diskdrive id: wmic DISKDRIVE GET SerialNumber
        // wmic command for cpu id : wmic cpu get ProcessorId
        //Process process = Runtime.getRuntime().exec(new String[]{"wmic", "bios", "get", "serialnumber"});

        try {
            Process process = Runtime.getRuntime().exec(args);
            process.getOutputStream().close();

            // читаем все в строку - с именем параметра, его значением и переносами строк
            StringWriter writer = new StringWriter();
            IOUtils.copy(process.getInputStream(), writer);
            String paramValue = writer.toString();

            return paramValue;

        } catch (IOException e) {
            throw new RuntimeException(e);
        }
    }
}
