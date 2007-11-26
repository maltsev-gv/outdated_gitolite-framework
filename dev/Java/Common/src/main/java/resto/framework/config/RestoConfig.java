package resto.framework.config;

import org.apache.log4j.Logger;

import java.io.IOException;
import java.io.InputStream;
import java.math.BigDecimal;
import java.net.InetAddress;
import java.util.HashMap;
import java.util.Map;
import java.util.Properties;

/**
 * Конфигурация системы.
 * <p>
 * Свойства читаются из файлов crm.properties и alt.crm.properties из classpath.
 *
 */
public final class RestoConfig
{

    private static final Logger LOG = Logger.getLogger(RestoConfig.class);

    private static final Properties properties = loadRestoProperties();

    private RestoConfig() {}

    private static Properties loadRestoProperties()
    {
        String name = "/crm.properties";
        Properties p = loadProperties(name);
        name = "/alt.crm.properties";
        p.putAll(loadProperties(name));
        String localAddr = "localhost";
        try {
            localAddr = InetAddress.getLocalHost().getHostName();
        } catch (Exception e)
        {
        }
        Properties substitutions = new Properties();
        substitutions.put("localhost", localAddr);
        for (Object key : p.keySet()) {
            p.put(key, PropertiesUtils.substituteProperties(p.getProperty((String) key), substitutions));
        }
        p.putAll(System.getProperties());
        return p;
    }

    public static Properties loadProperties(String name)
    {
        Properties p = new Properties();
        try {
            InputStream stream = RestoConfig.class.getResourceAsStream(name);
            if (stream != null) p.load(stream);
        } catch (IOException e) {
            LOG.error("Can't load resto properties", e);
        }
        return p;
    }

    static {
        LOG.info("Resto home: " + getRestoHome());
        LOG.info("Exchange dir: " + getExchangeDir());
    }

    public static Properties getProperties()
    {
        return properties;
    }

    public static Map<String, String> getProperties(String prefix)
    {
        Map<String, String> result = new HashMap<String, String>();
        for (Object nameObj : properties.keySet()) {
            String name = nameObj.toString();
            if (name.startsWith(prefix)) {
                result.put(name.substring(prefix.length()), properties.getProperty(name));
            }
        }
        return result;
    }

    public static String getProperty(String name, String defaultValue)
    {
        String value = getProperty(name);
        return value != null ? value : defaultValue;
    }

    public static String getProperty(String name)
    {
        return properties.getProperty(name);
    }

    public static int getProperty(String name, int defaultValue)
    {
        if (properties.containsKey(name))
            try {
                return Integer.parseInt(getProperty(name));
            } catch (NumberFormatException e) {
                LOG.warn("Cannot parse int property '" + name + "'", e);
            }
        return defaultValue;
    }

    public static boolean getProperty(String name, boolean defaultValue)
    {
        if (properties.containsKey(name))
            return "true".equals(properties.get(name));
        return defaultValue;
    }

    public static BigDecimal getProperty(String name, BigDecimal defaultValue)
    {
        if (properties.containsKey(name))
            try {
                return new BigDecimal(getProperty(name));
            } catch (NumberFormatException e) {
                LOG.warn("Cannot parse BigDecimal property '" + name + "'", e);
            }
        return defaultValue;
    }

    public static String getRestoHome()
    {
        return getProperty("resto.home", "c:/CRMHome");
    }

    public static String getExchangeDir()
    {
        return getProperty("resto.exchange", getRestoHome());
    }

}
