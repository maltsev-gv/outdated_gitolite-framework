package resto.framework.config;

import org.apache.log4j.Logger;

import java.io.IOException;
import java.io.InputStream;
import java.math.BigDecimal;
import java.net.InetAddress;
import java.util.HashMap;
import java.util.Map;
import java.util.Properties;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

import resto.framework.core.RestoException;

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
            p.put(key, substituteProperties(p.getProperty((String) key), substitutions));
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

    /**
     * Заменяет вхождения вида "${prop}" на значения свойств с именем "prop".
     */
    public static String substituteProperties(String text, Properties properties)
    {
        StringBuffer result = new StringBuffer(text.length());
        Matcher matcher = Pattern.compile("\\$\\{((\\w|\\.|\\-)+)\\}").matcher(text);

        while (matcher.find()) {
            String propName = matcher.group(1);
            String value = properties.getProperty(propName);
            if (value != null) {
                matcher.appendReplacement(result, value);
            } else {
                throw new RestoException("Undefined property: " + propName + " in " + properties + "\ntext:\n" + text);
            }
        }

        //Если не было вхождений - возвращаем исходный текст
        if (result.length() == 0) return text;

        matcher.appendTail(result);
        return result.toString();
    }

}
