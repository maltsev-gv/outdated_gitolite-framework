package resto.licensing;

import resto.utils.Exceptions;
import org.apache.commons.lang.StringUtils;
import org.w3c.dom.Attr;
import org.w3c.dom.Document;
import org.w3c.dom.Node;
import org.w3c.dom.NodeList;
import org.xml.sax.SAXException;
import resto.utils.Util;

import javax.xml.parsers.DocumentBuilder;
import javax.xml.parsers.DocumentBuilderFactory;
import javax.xml.parsers.ParserConfigurationException;
import javax.xml.transform.TransformerException;
import javax.xml.transform.TransformerFactory;
import javax.xml.transform.dom.DOMSource;
import javax.xml.transform.stream.StreamResult;
import javax.xml.xpath.XPath;
import javax.xml.xpath.XPathConstants;
import javax.xml.xpath.XPathExpressionException;
import javax.xml.xpath.XPathFactory;
import java.io.File;
import java.io.IOException;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.ArrayList;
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
    /** Версия, для контроля подписи, привязаной к версии. */
    private String version = "";

    private static final String DIGEST_ALGORITHM = "SHA";
    private static final String COMMAND_SIGN = "sign";
    private static final String COMMAND_SIGNATURE = "signature";

    public final void checkBlackListSignature() {
        if (!StringUtils.isEmpty(version)) {
            try {
                if (getSignature() == null) {
                    throw Exceptions.illegalState("List is not signed.");
                } else if (!getSignature().equals(calculateSignature())) {
                    throw Exceptions.illegalState("List digest is incorrect.");
                }
            } catch (NoSuchAlgorithmException e) {
                throw Exceptions.illegalState("Digest algorithm not supported by system.");
            }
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

    public final String getSignature()
    {
        return signature;
    }

    public final void setSignature(String signature)
    {
        this.signature = signature;
    }

    public final String calculateSignature() throws NoSuchAlgorithmException
    {
        final String digestInputString = version + '@' + StringUtils.join(getCanceledLicenseKeys(), ';');
        return getDigest(digestInputString);
    }

    private String getDigest(String digestInputString) throws NoSuchAlgorithmException
    {
        return Util.convertToHex(
                MessageDigest.getInstance(DIGEST_ALGORITHM).digest(
                        digestInputString.getBytes()));
    }

    public static void main(String[] args)
            throws NoSuchAlgorithmException, ParserConfigurationException, IOException, SAXException,
            XPathExpressionException, TransformerException
    {
        if (args.length == 0) {
            System.out.println("Usages:");
            System.out.println("  java resto.licensing.LicenseBlackList <command> [<command arguments>]");
            System.out.println();
            System.out.println("  Signing blacklist:");
            System.out.println("    java resto.licensing.LicenseBlackList sign <black-list-spring-file> <version>");
            System.out.println("      where:");
            System.out.println("        <black-list-spring-file> ");
            System.out.println("        <version> - full version of system");
            return;
        }
        
        final String command = args[0];
        if (COMMAND_SIGN.equalsIgnoreCase(command)
                || COMMAND_SIGNATURE.equalsIgnoreCase(command)) {
            // подписываем чёрный список в spring-config-е
            if (args.length != 3) {
                throw Exceptions.illegalArgument(
                        "Wrong number of arguments for command SIGN\n(expected two arguments: <black-list-spring-file> <version>)"
                );
            }
            final File xmlFile = new File(args[1]);
            final String version = args[2];
            final DocumentBuilder documentBuilder = DocumentBuilderFactory.newInstance().newDocumentBuilder();
            final Document document = documentBuilder.parse(xmlFile);
            final XPath xPath = XPathFactory.newInstance().newXPath();

            final NodeList valueNodes = (NodeList)
                    xPath.compile("//bean[@class='resto.licensing.LicenseBlackList']/property[@name='canceledLicenseKeys']//value")
                    .evaluate(document, XPathConstants.NODESET);

            LicenseBlackList blackList = new LicenseBlackList();
            blackList.setVersion(version);
            final Collection<String> keys = new ArrayList<String>();
            for (int i = 0; i < valueNodes.getLength(); i++) {
                keys.add(valueNodes.item(i).getTextContent());
            }
            blackList.setCanceledLicenseKeys(keys);

            final String signature = blackList.calculateSignature();


            if (COMMAND_SIGN.equalsIgnoreCase(command)) {
                final Node blackListBeanNode = (Node)
                        xPath.compile("//bean[@class='resto.licensing.LicenseBlackList']")
                                .evaluate(document, XPathConstants.NODE);
                final Attr signatureAttribute = document.createAttribute("p:signature");
                signatureAttribute.setValue(signature);
                blackListBeanNode.getAttributes().setNamedItem(signatureAttribute);

                DOMSource source = new DOMSource(document);
                StreamResult result = new StreamResult(xmlFile);
                TransformerFactory.newInstance().newTransformer().transform(source, result);
            } else {
                System.out.println("signature: " + signature);
            }
        } else {
            throw Exceptions.illegalArgument("Unknown command: %s", args[0]);
        }
    }

    public String getVersion()
    {
        return version;
    }

    public void setVersion(String version)
    {
        this.version = version;
    }
}
