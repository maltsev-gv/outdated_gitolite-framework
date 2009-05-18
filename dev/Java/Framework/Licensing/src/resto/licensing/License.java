package resto.licensing;

import org.joda.time.DateTimeZone;
import org.joda.time.LocalDate;

import java.io.ByteArrayInputStream;
import java.io.ByteArrayOutputStream;
import java.io.IOException;
import java.io.ObjectInputStream;
import java.io.ObjectOutputStream;
import java.io.PrintWriter;
import java.io.StringWriter;
import java.io.InputStream;
import java.io.UnsupportedEncodingException;
import java.math.BigDecimal;
import java.math.BigInteger;
import java.math.RoundingMode;
import java.security.MessageDigest;
import java.text.SimpleDateFormat;
import java.util.Arrays;
import java.util.Calendar;
import java.util.Date;
import java.util.List;
import java.util.concurrent.TimeUnit;

public class License
{
    public static final String FILE_NAME = "license.properties";
    public static final SimpleDateFormat DATE_FORMAT = new SimpleDateFormat("HH:mm dd.MM.yyyy");
    public static final String SERIAL_CHARSET = "CP866";
    private Date validTill;
    private short maxClients;
    private String hash;
    private boolean demo;
    private String companyName;
    private static final int NOT_DEMO_KEY_PREFIX = 1091854492;
    private static final int DEMO_KEY_PREFIX = 1487061354;
    private static final String WHOLE_HEX_FORMAT = "%016x";
    private static final String HALF_HEX_FORMAT = "%08x";
    private static final long MILLIS_PER_DAY = TimeUnit.DAYS.toMillis(1);
    private static final BigDecimal V = new BigDecimal(1.2).setScale(1, RoundingMode.HALF_UP);
    // TODO дата, до которой действуют старые лицензии, убрать по истечении срока
    public static final Date OLD_LICENSES_EXPIRATION_DATE;

    static {
        Calendar oldLicenseExpireCalendar = Calendar.getInstance();
        oldLicenseExpireCalendar.set(Calendar.YEAR, 2009);
        oldLicenseExpireCalendar.set(Calendar.MONTH, Calendar.JUNE);
        oldLicenseExpireCalendar.set(Calendar.DATE, 1);
        oldLicenseExpireCalendar.set(Calendar.HOUR_OF_DAY, 0);
        oldLicenseExpireCalendar.set(Calendar.MINUTE, 0);
        oldLicenseExpireCalendar.set(Calendar.SECOND, 0);
        OLD_LICENSES_EXPIRATION_DATE = oldLicenseExpireCalendar.getTime();
    }

    public License(Date validTill, String companyName, short maxClients)
    {
        this.companyName = companyName;
        if (validTill != null) {
            // отрезаем от даты время, чтобы правильно генерился хэш
            short validDays = (short) (validTill.getTime() / MILLIS_PER_DAY);
            this.validTill = new Date(validDays * MILLIS_PER_DAY);
            if (!isSameDay(validTill, this.validTill)) {
                this.validTill = new Date((validDays + 1) * MILLIS_PER_DAY);
            }
        } else {
            this.validTill = new Date(0);
        }
        this.maxClients = maxClients;
    }

    private boolean isSameDay(Date date1, Date date2)
    {
        if (date1 == null || date2 == null) {
            throw new IllegalArgumentException("The date must not be null");
        }
        Calendar cal1 = Calendar.getInstance();
        cal1.setTime(date1);
        Calendar cal2 = Calendar.getInstance();
        cal2.setTime(date2);
        if (cal1 == null || cal2 == null) {
            throw new IllegalArgumentException("The date must not be null");
        }
        return (cal1.get(Calendar.ERA) == cal2.get(Calendar.ERA) &&
                cal1.get(Calendar.YEAR) == cal2.get(Calendar.YEAR) &&
                cal1.get(Calendar.DAY_OF_YEAR) == cal2.get(Calendar.DAY_OF_YEAR));
    }

    public boolean isValidFor(List<InstallationInfo> installationInfos)
    {
        if (installationInfos.isEmpty()) {
            throw new RuntimeException("You computer doesn't have any mac adress, license couldn't be validated");
        }
        for (InstallationInfo info : installationInfos) {
            if (getHash(this, info).equals(hash)) {
                return true;
            }
        }
        return isValidOldLicense(installationInfos, new Date());
    }

    // TODO убрать поддержку старых лецензий после обновления всех старых лицензий на новые или после 1 марта 2009
    public boolean isValidOldLicense(List<InstallationInfo> installationInfos, Date date)
    {
        for (InstallationInfo info : installationInfos) {
            if (getOldHash(this, info).equals(hash)) {
                return OLD_LICENSES_EXPIRATION_DATE.after(date);
            }
        }
        return false;
    }


    private static String sprintf(String fmt, Object... args)
    {
        //TODO        return String.format(fmt, args);
        StringWriter w = new StringWriter();
        new PrintWriter(w).format(fmt, args);
        return w.toString();
    }

    public static String getHash(License license, InstallationInfo info)
    {
        return getHash(license, info, true);
    }

    public static String getOldHash(License license, InstallationInfo info)
    {
        return getHash(license, info, false);
    }

    private static String getHash(License license, InstallationInfo info, boolean newLicenseVersion)
    {
        try {
            MessageDigest messageDigest = MessageDigest.getInstance("SHA-1");
            messageDigest.reset();

            StringBuilder builder = new StringBuilder();

            builder.append(license.companyName).append('_').
                    append(info.getEdition()).append('_').
                    append(license.maxClients).append('_').
                    append(license.validTill.getTime());

            if (!license.demo) {
                builder.append('_').append(info.getHardwareId());
            }

            if (newLicenseVersion) {
                builder.append('_').append(V);
            }

            byte[] bytes = messageDigest.digest(builder.toString().getBytes(SERIAL_CHARSET));
            StringBuilder r = new StringBuilder();
            for (int i = 0; i < 5; i++) {
                byte[] part = Arrays.copyOfRange(bytes, i * 4, (i + 1) * 4);
                r.append(sprintf(HALF_HEX_FORMAT, new BigInteger(1, part)));
                if (i != 4) {
                    r.append('-');
                }
            }

            return r.toString().toUpperCase();
        } catch (Exception e) {
            throw new RuntimeException("Unexpected error", e);
        }
    }

    public void setHash(String hash)
    {
        this.hash = hash;
    }

    public Date getValidTill()
    {
        return validTill;
    }

    private static int toInt(byte[] bytes)
    {
        if (bytes.length != 4) {
            throw new RuntimeException("Invalid size: " + bytes.length);
        }
        return ((bytes[0] & 0xFF) << 24)
                | ((bytes[1] & 0xFF) << 16)
                | ((bytes[2] & 0xFF) << 8)
                | (bytes[3] & 0xFF);
    }

    private static short toShort(byte[] bytes)
    {
        if (bytes.length != 2) {
            throw new RuntimeException("Invalid size: " + bytes.length);
        }
        return (short) (((bytes[0] & 0xFF) << 8) | (bytes[1] & 0xFF));
    }

    private static byte[] toByteArray(int x)
    {
        byte[] buf = new byte[4];
        buf[0] = (byte) ((x & 0xFF000000) >>> 24);
        buf[1] = (byte) ((x & 0x00FF0000) >>> 16);
        buf[2] = (byte) ((x & 0x0000FF00) >>> 8);
        buf[3] = (byte) ((x & 0x000000FF));
        return buf;
    }

    private static byte[] toByteArray(short x)
    {
        byte[] buf = new byte[2];
        buf[0] = (byte) ((x & 0x0000FF00) >>> 8);
        buf[1] = (byte) ((x & 0x000000FF));
        return buf;
    }


    public String getKey()
    {
        short validDays = (short) (validTill.getTime() / MILLIS_PER_DAY);
        byte bytes[] = new byte[8];
        byte[] validBuf = toByteArray(validDays);
        byte[] clientsBuf = toByteArray(maxClients);
        byte[] demoBuf = toByteArray(demo ? DEMO_KEY_PREFIX : NOT_DEMO_KEY_PREFIX);
        for (int i = 0; i < 8; i++) {
            if (i % 2 == 0) {
                bytes[i] = demoBuf[i / 2];
            } else {
                int j = i / 2;
                bytes[i] = j % 2 == 0 ? validBuf[j / 2] : clientsBuf[j / 2];
            }
        }
        String typeHex = sprintf(WHOLE_HEX_FORMAT, new BigInteger(1, bytes)).toUpperCase();
        return typeHex.substring(0, 8) + "-" + typeHex.substring(8) + "-" + hash;
    }

    public static License restore(String str)
    {
        try {
            byte[] buf = str.getBytes(SERIAL_CHARSET);
            return restore(new ByteArrayInputStream(buf));
        } catch (UnsupportedEncodingException e) {
            throw new RuntimeException(e);
        }
    }

    public static License restore(InputStream in)
    {
        try {
            ObjectInputStream objIn = new ObjectInputStream(in);
            try {
                String companyName = (String) objIn.readObject();
                String key = (String) objIn.readObject();
                return restore(key, companyName);
            } finally {
                objIn.close();
            }
        } catch (Exception e) {
            throw new RuntimeException("Failed to restore license", e);
        }
    }

    public static License restore(String key, String companyName)
    {
        String[] parts = key.split("-");
        byte[] typeInfo = new BigInteger(parts[0] + parts[1], 16).toByteArray();
        byte[] validBytes = new byte[2];
        byte[] clientsBytes = new byte[2];
        byte[] demoBytes = new byte[4];
        for (int i = 0; i < 8; i++) {
            if (i % 2 == 0) {
                demoBytes[i / 2] = typeInfo[i];
            } else {
                int j = i / 2;
                if (j % 2 == 0) {
                    validBytes[j / 2] = typeInfo[i];
                } else {
                    clientsBytes[j / 2] = typeInfo[i];
                }
            }
        }
        short validDays = toShort(validBytes);
        int demoKey = toInt(demoBytes);
        short maxClients = toShort(clientsBytes);
        boolean demo;
        if (demoKey == DEMO_KEY_PREFIX) {
            demo = true;
        } else if (demoKey == NOT_DEMO_KEY_PREFIX) {
            demo = false;
        } else {
            throw new RuntimeException("License is corrupted");
        }

        String hash = key.substring(parts[0].length() + parts[1].length() + 2);
        License license = new License(new Date(validDays * MILLIS_PER_DAY), companyName, maxClients);
        license.setHash(hash);
        license.demo = demo;
        return license;
    }


    public String getCompanyName()
    {
        return companyName;
    }

    public String save()
    {
        ByteArrayOutputStream out = new ByteArrayOutputStream();
        try {
            String key = getKey();
            ObjectOutputStream objOut = new ObjectOutputStream(out);
            objOut.writeObject(companyName);
            objOut.writeObject(key);
            return new String(out.toByteArray(), SERIAL_CHARSET);
        } catch (IOException e) {
            throw new RuntimeException("Failed to save license", e);
        }
    }

    public void setDemo(boolean demo)
    {
        this.demo = demo;
    }


    public boolean equals(Object o)
    {
        if (this == o) {
            return true;
        }
        if (o == null || getClass() != o.getClass()) {
            return false;
        }

        License license = (License) o;

        return demo == license.demo &&
                maxClients == license.maxClients &&
                companyName.equals(license.companyName) &&
                hash.equals(license.hash) &&
                isSameDay(validTill, license.validTill);

    }

    public int hashCode()
    {
        int result;
        result = hash.hashCode();
        result = 31 * result + (demo ? 1 : 0);
        result = 31 * result + companyName.hashCode();
        result = 31 * result + maxClients;
        return result;
    }


    public boolean isDemo()
    {
        return demo;
    }

    public String toString()
    {
        return "(" + validTill + "=" + validTill.getTime() + ") [" + demo + "] " + getKey();
    }

    public short getMaxClients()
    {
        return maxClients;
    }

    public boolean isTimeLimited()
    {
        long validTillMillis = getValidTill().getTime();
        return validTillMillis != 0;
    }

    public boolean isExpiredFor(Date checkDate)
    {
        final LocalDate localExpireDate = new LocalDate(validTill, DateTimeZone.UTC);
        final LocalDate checkLocalDate = LocalDate.fromDateFields(checkDate);
        return isTimeLimited() && localExpireDate.isBefore(checkLocalDate);
    }

}
