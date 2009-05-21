package resto.licensing;

import org.apache.commons.lang.StringUtils;
import resto.utils.Util;

import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.Collection;
import java.util.HashSet;

/**
 * Черный список лицензий (отозванные лицензии).
 */
public class LicenseBlackList
{
    /** Список ключей лицензий. */
    private Collection<String> canceledLicenseKeys = new HashSet<String>();
    /** Подпись для защиты списка лицензий от модификации. */
    private String signature;
    private static final String DIGEST_ALGORITHM = "SHA";

    final void checkBlackListSignature() {
        try {
            if (getSignature() == null || !getSignature().equals(calculateSignature())) {
                throw new IllegalStateException("List digest is incorrect.");
            }
        } catch (NoSuchAlgorithmException e) {
            throw new IllegalStateException("Digest algorithm not supported by system.");
        }
    }

    public final boolean isLicenseCanceled(String licenseKey) {
        checkBlackListSignature();
        return canceledLicenseKeys.contains(licenseKey);
    }

    public final boolean isLicenseCanceled(License license) {
        return isLicenseCanceled(license.getKey());
    }

    public final Collection<String> getCanceledLicenseKeys()
    {
        return canceledLicenseKeys;
    }

    public final void setCanceledLicenseKeys(Collection<String> canceledLicenseKeys)
    {
        this.canceledLicenseKeys = canceledLicenseKeys;
    }

    final String getSignature()
    {
        return signature;
    }

    public final void setSignature(String signature)
    {
        this.signature = signature;
    }

    public final String calculateSignature() throws NoSuchAlgorithmException
    {
        return Util.convertToHex(
                MessageDigest.getInstance(DIGEST_ALGORITHM).digest(
                        StringUtils.join(getCanceledLicenseKeys(), ';').getBytes()));
    }

    public static void main(String[] args) throws NoSuchAlgorithmException
    {
        System.out.println(new LicenseBlackList().calculateSignature());
    }
}
