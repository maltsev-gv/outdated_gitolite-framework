package resto.framework.config;

import resto.framework.core.RestoException;

import java.util.Properties;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * Author: Vladimir Klimontovich (vladimir_k@resto.su)
 * Created: 06.03.2007 21:20:45
 * Copyright (c) Resto Software.
 */
public class PropertiesUtils
{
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
                matcher.appendReplacement(result, value.replaceAll("\\\\", "\\\\\\\\"));
            } else {
                throw new RestoException("Undefined property: " + propName + " in " + properties + "\ntext:\n" + text);
            }
        }

        //Если не было вхождений - возвращаем исходный текст
        if (result.length() == 0) return text;

        matcher.appendTail(result);
        return result.toString();
    }

    public static void substituteProperties(Properties where, Properties properties)
    {
        for (Object _key : where.keySet()) {
            String key = (String)_key;
            where.setProperty(key, substituteProperties(where.getProperty(key), properties));
        }
    }
}
