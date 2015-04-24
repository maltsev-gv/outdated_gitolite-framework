package resto.licensing;

import junit.framework.Assert;
import junit.framework.TestCase;
import org.apache.commons.lang3.StringEscapeUtils;

import java.util.regex.Pattern;

/**
 * Проверяем наши hardwareId, полученные разными способами, на одинаковость.
 */
@SuppressWarnings("UseOfSystemOutOrSystemErr")
public class TestLicenseHardwareId extends TestCase {

    private static final Pattern WMIC_EXE_PATTERN = Pattern.compile(
        "SerialNumber[ ]*  \r\r\n" +
        "[0-9a-zA-Z]*[ ]*  \r\r\n\r\r\n" +
        "ProcessorId[ ]*  \r\r\n" +
        "[0-9a-zA-Z]*[ ]*  \r\r\n\r\r\n" +
        "SerialNumber[ ]*  \r\r\n" +
        "[0-9a-zA-Z ]*[ ]*  \r\r\n\r\r\n");

    /**
     * Проверяем данные об оборудовании, полученные разными способами, на одинаковость.
     */
    public void testHardwareIdEquality() {
        String wmiс36Info = HardwareIdHelper.getHardwareInfoUsingWmiConsole();
        String wmia36Info = HardwareIdHelper.getHardwareInfoUsingWmiApi();

        // подчеркиваем различия в пробелах
        System.out.println(StringEscapeUtils.escapeJava(wmiс36Info));
        System.out.println(StringEscapeUtils.escapeJava(wmia36Info));

        Assert.assertEquals("HardwareInfos are not compatible!", wmiс36Info, wmia36Info);

        Assert.assertTrue(
            String.format("wmic.exe hardwareInfo not matches its format: %s. Expected: %s",
                StringEscapeUtils.escapeJava(wmiс36Info), WMIC_EXE_PATTERN.pattern()),
            WMIC_EXE_PATTERN.matcher(wmiс36Info).matches());

        Assert.assertTrue(
            String.format("wmi api hardwareInfo not matches its format: %s. Expected: %s",
                StringEscapeUtils.escapeJava(wmia36Info), WMIC_EXE_PATTERN.pattern()),
            WMIC_EXE_PATTERN.matcher(wmia36Info).matches());
    }
}
