package resto.licensing;

import resto.db.DataClass;

import java.util.List;
import java.util.ArrayList;

@DataClass
public class InstallationInfo
{
    private final String edition;
    private final String hardwareId;

    public InstallationInfo(String edition, String hardwareId)
    {
        this.edition = edition;
        this.hardwareId = hardwareId;
    }

    public String getEdition()
    {
        return edition;
    }

    public String getHardwareId()
    {
        return hardwareId;
    }

    public String toString()
    {
        return edition + ":" + hardwareId;
    }
}
