package resto.licensing;

import junit.framework.Assert;
import junit.framework.TestCase;

/**
 * Проверяем наши hardwareId, полученные разными способами, на одинаковость.
 */
public class TestLicenseHardwareId extends TestCase {
    /**
     * Проверяем данные об оборудовании, полученные разными способами, на одинаковость.
     */
    public void testHardwareIdEquality() {
        String wmiс36Info = HardwareIdHelper.getHardwareInfoUsingWmiConsole();
        String wmia36Info = HardwareIdHelper.getHardwareInfoUsingWmiApi();

        // подчеркиваем различия в пробелах
        System.out.println(replaceWhiteSpace(wmiс36Info));
        System.out.println(replaceWhiteSpace(wmia36Info));

        Assert.assertEquals("HardwareIds are not compatible!", wmiс36Info, wmia36Info);
    }

    private static String replaceWhiteSpace(String s) {
        return s
            .replaceAll(" ", "_")
            .replaceAll("\r", "r")
            .replaceAll("\n", "n");
    }
}
