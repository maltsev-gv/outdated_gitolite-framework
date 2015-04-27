package resto.licensing;

import com.google.common.base.Function;
import com.google.common.collect.Iterators;
import com.google.common.collect.Lists;
import org.apache.commons.io.FileUtils;
import org.apache.commons.io.IOUtils;
import org.apache.commons.lang3.StringEscapeUtils;
import org.apache.commons.lang3.StringUtils;
import org.apache.commons.lang3.Validate;
import org.apache.log4j.Logger;
import org.intellij.lang.annotations.PrintFormat;
import resto.RestoException;

import java.io.File;
import java.io.FileWriter;
import java.io.IOException;
import java.io.InputStream;
import java.math.BigInteger;
import java.net.Inet4Address;
import java.net.InetAddress;
import java.net.NetworkInterface;
import java.net.SocketException;
import java.nio.charset.Charset;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Enumeration;
import java.util.Iterator;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Set;
import java.util.regex.Pattern;

/**
 * TODO при следующем изменении алгоритма hardwareId применять StringUtils.deleteWhitespace(data) перед getBytes;
 * Изменения синхронизировать с newHardwareId.jsp!
 *
 * @see /service/maintance/newHardwareId.jsp
 */
public class HardwareIdHelper {
    private static final Logger LOG;
    private static final MessageDigest DIGEST;
    private static final Charset TERMINAL_CHARSET;

    private static final List<String> MAC_ADDRESSES = Lists.newArrayList();
    private static String hardwareInfo = null;

    /**
     * Шаблон правильного вывода wmic.exe.
     * Успешный запуск wmic.exe от неуспешного нельзя отличить по формальным признакам.
     */
    private static final Pattern WMIC_EXE_PATTERN = Pattern.compile(
        "SerialNumber[ ]*  [\r\n]+" +
        "[0-9a-zA-Z]*[ ]*  [\r\n]+" +
        "ProcessorId[ ]*  [\r\n]+" +
        "[0-9a-zA-Z]*[ ]*  [\r\n]+" +
        "SerialNumber[ ]*  [\r\n]+" +
        "[0-9a-zA-Z ]*[ ]*  [\r\n]+");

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

        // TODO: найти способ определять кодировку терминала Windows. Hint: это НЕ file.encoding.
        TERMINAL_CHARSET = Charset.forName("CP866");

        hardwareInfo = getHardwareInfo();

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
     * <ol>
     * <li>Eсли wmic.exe нет (как на windows xp), или vbasic не сработал ---
     * пользуемся другим оставшимся вариантом.</li>
     * <li>Если wmic.exe и vbasic дают одинаковый результат --- пользуемся им.</li>
     * <li>Если результат разный, пользуемся wmic.exe.</li>
     * </ol>
     * <p/>
     * Хотя вызов api через vbasic надежнее, нам нужно, чтобы результат совпадал со старыми версиями.
     */
    public static String getHardwareInfo() {
        Set<String> infoVersions = new LinkedHashSet<>();

        try {
            infoVersions.add(getHardwareInfoUsingWmiApi());
        } catch (RuntimeException e) {
            log("wmic api call failed:%n%s", e.getMessage());
        }

        try {
            infoVersions.add(getHardwareInfoUsingWmiConsole());
        } catch (RuntimeException e) {
            log("wmic.exe call failed:%n%s", e.getMessage());
        }

        Iterator<String> iterator = infoVersions.iterator();

        if (!iterator.hasNext()) {
            throw new RestoException("Cannot get hardware info. See full.log for details.");
        }

        String info = iterator.next();

        if (iterator.hasNext()) {
            log("Ambiguous hardwareInfo!%nUsing:%n%s%nIgnoring:%n%s",
                info,
                StringUtils.join(
                    Iterators.transform(iterator, new Function<String, String>() {
                        @Override
                        public String apply(String input) {
                            return StringEscapeUtils.escapeJava(input);
                        }
                    }), System.lineSeparator()));
        } else {
            log("hardwareInfo:%n%s", StringEscapeUtils.escapeJava(info));
        }

        return info;
    }

    /**
     * wmic.exe отсутствует в Windows XP Home и Windows XP Embedded POS Ready 2009.
     *
     * @since 3.6
     */
    public static String getHardwareInfoUsingWmiConsole() {
        String info =
            getPropertyFromCmd("wmic", "baseboard", "get", "serialnumber") +
            getPropertyFromCmd("wmic", "cpu", "get", "processorid") +
            getPropertyFromCmd("wmic", "bios", "get", "serialnumber");

        if (!WMIC_EXE_PATTERN.matcher(info).matches()) {
            throw new RestoException("wmic output is corrupted, ignoring:%n%s",
                StringEscapeUtils.escapeJava(info));
        }

        return info;
    }

    /**
     * Имитируем вывод консольной команды wmic. Она делает две гадости:
     * 1) Дополняет пробелами до фиксированной ширины выводимые значения и названия колонок
     * 2) Использует в качестве разделителя строк дикую комбинацию \r\r\n
     * 3) Причем на Windows XP разделители другие
     * <p/>
     * WMI и VBScript есть во всех поддерживаемых нами версиях windows.
     */
    public static String getHardwareInfoUsingWmiApi() {
        File vbsFile = null;
        try {
            InputStream vbsIn = HardwareIdHelper.class.getResourceAsStream("getHardwareInfo.vbs");
            Validate.notNull(vbsIn, "Resource not found: getHardwareInfo.vbs");
            // Если при локальном запуске тут падает NPE,
            // запустите ClassConverter или ant server-build-without-convert,
            // чтобы скрипт скопировался в /classes/.
            String vbsSource = IOUtils.toString(vbsIn, "UTF-8");

            // Копируем из jar-ки во временный файл, потому что cscript не умеет принимать команды из потока ввода
            vbsFile = File.createTempFile("iiko", ".vbs");
            try (
                FileWriter vbsWriter = new FileWriter(vbsFile)
            ) {
                // не было времени учить бейсик, чтобы убрать копипаст
                vbsWriter.write(vbsSource);
            }
            String vbsOutput = getPropertyFromCmd("cscript", "//Nologo", vbsFile.getAbsolutePath());
            vbsOutput = vbsOutput.replaceAll("\r\n", "\r\r\n");

            // вывод wmic.exe получается разным на XP и семерке
            if ("Windows XP".equals(System.getProperty("os.name"))) {
                vbsOutput = vbsOutput.replaceAll("\r\r\n\r\r\n", "\r\r\n\r\n");
            }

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
            String paramValue = IOUtils.toString(process.getInputStream(), TERMINAL_CHARSET.name());
            String errorValue = IOUtils.toString(process.getErrorStream(), TERMINAL_CHARSET.name());
            int exitValue = process.waitFor();

            if ((exitValue != 0) || !errorValue.isEmpty()) {
                throw new RestoException("Command execution failed (exit code %d):%n%s%n%s",
                    exitValue, errorValue, paramValue);
            }

            return paramValue;
        } catch (InterruptedException | IOException e) {
            throw new RuntimeException(e);
        }
    }
}
