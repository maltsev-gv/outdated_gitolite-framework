package resto.licensing;

import junit.framework.TestCase;

import java.util.List;
import java.util.ArrayList;

public class TestLicenseBlackList extends TestCase
{
    private LicenseBlackList blackList;

    @Override
    protected void setUp() throws Exception
    {
        super.setUp();

        final List<String> canceledLicenses = new ArrayList<String>();
        canceledLicenses.add("41001427-60009C10-1686451D-566FE8AF-DD6A3473-06DEA90B-4DE96778");
        canceledLicenses.add("41001427-60009C10-C3F53122-64CFE348-92BB8BD0-8FC7A057-03D3FF45");

        blackList = new LicenseBlackList();
        blackList.setCanceledLicenseKeys(canceledLicenses);
        blackList.setVersion("first");
        blackList.setSignature(blackList.calculateSignature());
    }

    public void testSignatureCheck()
    {
        blackList.checkBlackListSignature();
        String signature = blackList.getSignature();
        blackList.setSignature("otherSihmature");
        try {
            blackList.checkBlackListSignature();
            fail("Exception should be throwed!");
        } catch (Exception e) {
            assertEquals(IllegalStateException.class, e.getClass()); 
        }

        blackList.setSignature(signature);
        blackList.checkBlackListSignature();
        blackList.setVersion("second");
        try {
            blackList.checkBlackListSignature();
            fail("Exception should be throwed when system version changed!");
        } catch (Exception e) {
            assertEquals(IllegalStateException.class, e.getClass());
        }
    }

    public void testLicenseCheck()
    {
        assertTrue(blackList.isLicenseCanceled("41001427-60009C10-1686451D-566FE8AF-DD6A3473-06DEA90B-4DE96778"));
        assertTrue(blackList.isLicenseCanceled("41001427-60009C10-C3F53122-64CFE348-92BB8BD0-8FC7A057-03D3FF45"));
        assertFalse(blackList.isLicenseCanceled("71001427-60009C10-C3F53122-64CFE348-92BB8BD0-8FC7A057-03D3FF45"));        
    }

    public void testLicenseAndVersionCheck()
    {
        assertTrue(blackList.isLicenseCanceled("41001427-60009C10-1686451D-566FE8AF-DD6A3473-06DEA90B-4DE96778"));
        assertTrue(blackList.isLicenseCanceled("41001427-60009C10-C3F53122-64CFE348-92BB8BD0-8FC7A057-03D3FF45"));
        assertFalse(blackList.isLicenseCanceled("71001427-60009C10-C3F53122-64CFE348-92BB8BD0-8FC7A057-03D3FF45"));
    }
}
