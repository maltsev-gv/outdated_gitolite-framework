package resto.licensing;

import java.util.List;
import java.util.ArrayList;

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

    public static List<InstallationInfo> getPossibleInfos(String edition)
    {
        ArrayList<InstallationInfo> r = new ArrayList<InstallationInfo>();
        for (String hardwareId : HardwareIdHelper.getAvailableIds()) {
            r.add(new InstallationInfo(edition, hardwareId));
        }
        return r;
    }

    public String toString()
    {
        return edition + ":" + hardwareId;
    }
}
