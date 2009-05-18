package resto.licensing;

import junit.framework.TestCase;
import org.apache.commons.lang.time.DateUtils;

import java.util.Calendar;
import java.util.Collections;
import java.util.Date;

public class TestLicense extends TestCase
{
    private static final long TEN_YEARS = 10L * 365L * 24L * 60L * 60L * 1000L;

    public void testDemo()
    {
        InstallationInfo installationInfo = new InstallationInfo("default", null);
        Date startDate = DateUtils.truncate(new Date(System.currentTimeMillis() + TEN_YEARS), Calendar.DAY_OF_MONTH);
        for (Date date = startDate; DateUtils.isSameDay(startDate, date); date = DateUtils.add(date, Calendar.HOUR_OF_DAY, 1)) {
            License license = new License(date, "RestoSoft", (short) 10);
            license.setDemo(true);
            license.setHash(License.getHash(license, installationInfo));
            System.out.println("Licence: " + license);
            validateKey(license.getKey());
            String serial = license.save();
            License deserial = License.restore(serial);
            assertEquals("License changed after load/save process", deserial, license);
            assertTrue("License is invalid", deserial.isValidFor(Collections.singletonList(installationInfo)));
            assertTrue("Wrong license valid till date", DateUtils.isSameDay(startDate, license.getValidTill()));
        }
    }
    public void testBounded()
    {
        InstallationInfo installationInfo = new InstallationInfo("default", HardwareIdHelper.getAvailableIds().get(0));
        Date startDate = DateUtils.truncate(new Date(System.currentTimeMillis() + TEN_YEARS), Calendar.DAY_OF_MONTH);
        for (Date date = startDate; DateUtils.isSameDay(startDate, date); date = DateUtils.add(date, Calendar.HOUR_OF_DAY, 1)) {
            License license = new License(date, "RestoSoft", (short) 10);
            license.setHash(License.getHash(license, installationInfo));
            System.out.println("Licence key: " + license.getKey());
            validateKey(license.getKey());
            String serial = license.save();
            License deserial = License.restore(serial);
            assertEquals("License changed after load/save process", deserial, license);
            assertTrue("License is invalid", deserial.isValidFor(Collections.singletonList(installationInfo)));
            assertTrue("Wrong license valid till date", DateUtils.isSameDay(startDate, license.getValidTill()));
        }
    }
    public void testUnbounded()
    {
        License license = new License(null, "RestoSoft", (short) 10);
        InstallationInfo installationInfo = new InstallationInfo("default", HardwareIdHelper.hardwareIdFromMacAddress("11-16-17-5B-2C-DA"));
        license.setHash(License.getHash(license, installationInfo));
        validateKey(license.getKey());
        System.out.println("Licence key: " + license.getKey());
        String serial = license.save();
        License deserial = License.restore(serial);
        assertEquals("License changed after load/save process", deserial, license);
        assertTrue("License is invalid", deserial.isValidFor(Collections.singletonList(installationInfo)));
        assertTrue("Unbounded lincese has non empty till date field", license.getValidTill().getTime() == 0);
    }


    private static void validateKey(String key)
    {
        String parts[] = key.split("-");
        assertEquals(parts.length, 7);
        for (String part : parts) {
            assertEquals(part.length(), 8);
        }
    }

    public void testOldLicense() {
        Date date = new Date();
        Calendar oldLicensesExpireCalendar = Calendar.getInstance();
        oldLicensesExpireCalendar.setTime(License.OLD_LICENSES_EXPIRATION_DATE);
        
        InstallationInfo installationInfo = new InstallationInfo("default", HardwareIdHelper.hardwareIdFromMacAddress("11-16-17-5B-2C-DA"));
        License license = new License(null, "RestoSoft", (short) 10);
        license.setHash(License.getOldHash(license, installationInfo));
        // проверяем поддержку старой лицензии
        if (oldLicensesExpireCalendar.after(date)) {
            assertTrue(license.isValidFor(Collections.singletonList(installationInfo)));
        }
        Calendar calendar = Calendar.getInstance();
        calendar.add(Calendar.DATE, -1);
        assertTrue(license.isValidOldLicense(Collections.singletonList(installationInfo), calendar.getTime()));

        assertFalse(license.isValidOldLicense(Collections.singletonList(installationInfo), License.OLD_LICENSES_EXPIRATION_DATE));

        license.setHash(License.getHash(license, installationInfo));
        assertFalse(license.isValidOldLicense(Collections.singletonList(installationInfo), License.OLD_LICENSES_EXPIRATION_DATE));
        assertTrue(license.isValidFor(Collections.singletonList(installationInfo)));
    }
}
