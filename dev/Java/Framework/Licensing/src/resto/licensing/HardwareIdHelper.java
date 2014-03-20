package resto.licensing;

import com.google.common.collect.Lists;
import org.apache.commons.io.FileUtils;
import org.apache.commons.io.IOUtils;
import org.apache.commons.lang.StringUtils;
import org.apache.log4j.Logger;
import org.intellij.lang.annotations.PrintFormat;

import java.io.File;
import java.io.FileWriter;
import java.io.IOException;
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

/**
 * TODO при следующем изменении алгоритма hardwareId применять StringUtils.deleteWhitespace(data) перед getBytes;
 *
 * @see /service/maintance/newHardwareId.jsp
 */
public class HardwareIdHelper {
    private static final Logger LOG;
    private static final MessageDigest DIGEST;

    private static final List<String> MAC_ADDRESSES = Lists.newArrayList();
    private static String hardwareInfo = null;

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

        String info;
        try {
            info = getHardwareInfoUsingWmiConsole();
        } catch (RuntimeException e) {
            log("wmic.exe not found (%s), using fallback mode...", e.getMessage());
            info = getHardwareInfoUsingWmiApi();
        }
        log("hardwareInfo:%n%s", info);
        hardwareInfo = info;

        try {
            DIGEST = MessageDigest.getInstance("MD5");
        } catch (NoSuchAlgorithmException e) {
            throw new RuntimeException("Can't initialize MD5 algorithm", e);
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
    private static void log(@PrintFormat String format, Object... args) {
        if (LOG == null) {
            System.out.printf(format, args);
            System.out.println();
        } else {
            if (LOG.isInfoEnabled()) {
                LOG.info(String.format(format, args));
            }
        }
    }

    /**
     * wmic.exe отсутствует в Windows XP Home и Windows XP Embedded POS Ready 2009.
     *
     * @since 3.6
     */
    public static String getHardwareInfoUsingWmiConsole() {
        return getPropertyFromCmd("wmic", "baseboard", "get", "serialnumber") +
               getPropertyFromCmd("wmic", "cpu", "get", "processorid") +
               getPropertyFromCmd("wmic", "bios", "get", "serialnumber");
    }

    /**
     * wmic.exe отсутствует в Windows XP Home и Windows XP Embedded POS Ready 2009.
     *
     * @since 3.7
     */
    public static String getHardwareInfoUsingWmiConsole37() {
        String wmicOutput = getHardwareInfoUsingWmiConsole();
        return StringUtils.deleteWhitespace(wmicOutput);
    }

    /**
     * Имитируем вывод консольной команды wmic. Она делает две гадости:
     * 1) Дополняет пробелами до фиксированной ширины выводимые значения и названия колонок
     * 2) Использует в качестве разделителя строк дикую комбинацию \r\r\n
     * <p/>
     * WMI и VBScript есть во всех поддерживаемых нами версиях windows.
     */
    public static String getHardwareInfoUsingWmiApi() {
        File vbsFile = null;
        try {
            vbsFile = File.createTempFile("wmi", ".vbs");
            try (
                FileWriter vbsWriter = new FileWriter(vbsFile)
            ) {
                // не было времени учить бейсик, чтобы убрать копипаст
                vbsWriter.write(
                    "Sub writeLine(columnSize, line)\n" +
                    "    WScript.Echo line & String(columnSize - Len(line), \" \")\n" +
                    "End Sub\n" +
                    "\n" +
                    "\n" +
                    "Set objLocator = CreateObject(\"WbemScripting.SWbemLocator\")\n" +
                    "Set objService = objLocator.ConnectServer(\".\", \"root\\cimv2\")\n" +
                    "objService.Security_.ImpersonationLevel = 3\n" +
                    "\n" +
                    "\n" +
                    "' =======================================================================\n" +
                    "Set baseboards = objService.ExecQuery(\"SELECT * FROM Win32_BaseBoard\")\n" +
                    "\n" +
                    "columnName = \"SerialNumber\"\n" +
                    "columnSize = Len(columnName)\n" +
                    "For each baseboard in baseboards\n" +
                    "    If Len(baseboard.SerialNumber) > columnSize Then columnSize = Len(baseboard.SerialNumber)\n" +
                    "Next\n" +
                    "columnSize = columnSize + 2\n" +
                    "\n" +
                    "writeLine columnSize, columnName\n" +
                    "For each baseboard in baseboards\n" +
                    "    writeLine columnSize, baseboard.SerialNumber\n" +
                    "Next\n" +
                    "WScript.Echo \"\"\n" +
                    "\n" +
                    "\n" +
                    "' =======================================================================\n" +
                    "Set processors = objService.ExecQuery(\"SELECT * FROM Win32_Processor\")\n" +
                    "\n" +
                    "columnName = \"ProcessorId\"\n" +
                    "columnSize = Len(columnName)\n" +
                    "For each processor in processors\n" +
                    "    If Len(processor.ProcessorId) > columnSize Then columnSize = Len(processor.ProcessorId)\n" +
                    "Next\n" +
                    "columnSize = columnSize + 2\n" +
                    "\n" +
                    "writeLine columnSize, columnName\n" +
                    "For each processor in processors\n" +
                    "    writeLine columnSize, processor.ProcessorId\n" +
                    "Next\n" +
                    "WScript.Echo \"\"\n" +
                    "\n" +
                    "\n" +
                    "' =======================================================================\n" +
                    "Set bioses = objService.ExecQuery(\"SELECT * FROM Win32_BIOS\")\n" +
                    "\n" +
                    "columnName = \"SerialNumber\"\n" +
                    "columnSize = Len(columnName)\n" +
                    "For each bios in bioses\n" +
                    "    If Len(bios.SerialNumber) > columnSize Then columnSize = Len(bios.SerialNumber)\n" +
                    "Next\n" +
                    "columnSize = columnSize + 2\n" +
                    "\n" +
                    "writeLine columnSize, columnName\n" +
                    "For each bios in bioses\n" +
                    "    writeLine columnSize, bios.SerialNumber\n" +
                    "Next\n" +
                    "WScript.Echo \"\"\n");
            }
            String vbsOutput = getPropertyFromCmd("cscript", "//Nologo", vbsFile.getAbsolutePath());
            vbsOutput = vbsOutput.replaceAll("\r\n", "\r\r\n");
            return vbsOutput;
        } catch (IOException e) {
            throw new RuntimeException(e);
        } finally {
            FileUtils.deleteQuietly(vbsFile);
        }
    }

    public static String hardwareIdFromMacAddress(String mac) {
        BigInteger macInteger = new BigInteger(mac.replace("-", ""), 16);
        String hardwareIdString = macInteger.toString() + hardwareInfo;
        return new BigInteger(1, doHash(hardwareIdString.getBytes())).toString();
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
            //noinspection UnnecessaryLocalVariable
            String paramValue = IOUtils.toString(process.getInputStream());

            return paramValue;
        } catch (IOException e) {
            throw new RuntimeException(e);
        }
    }
}
