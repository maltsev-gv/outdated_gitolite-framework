package resto.licensing;

import org.apache.log4j.Logger;

import java.net.InetAddress;
import java.net.NetworkInterface;
import java.net.SocketException;
import java.util.Date;
import java.util.Enumeration;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Map;
import java.util.Set;
import java.util.TreeSet;
import java.util.concurrent.Executors;
import java.util.concurrent.ScheduledExecutorService;
import java.util.concurrent.ScheduledFuture;
import java.util.concurrent.ThreadFactory;
import java.util.concurrent.TimeUnit;

public class LicenseCounter
{
    private static final Logger LOG = Logger.getLogger(LicenseCounter.class);
    private static final int ACCESS_TIMEOUT = 60*60*1000;
    private static final int ACCESS_CHECK_DELAY = 60*1000;
    private static final LicenseCounter INSTANCE = new LicenseCounter();
    private int maxClients = Integer.MAX_VALUE;
    private ScheduledFuture cleanTask = null;
    private Map<String, Long> mapHostAccess = new HashMap<String, Long>();
    private Set<String> localAddresses = new HashSet<String>();

    public LicenseCounter()
    {
        localAddresses.add("127.0.0.1");
        localAddresses.add("localhost");
        try {
            if (LOG.isDebugEnabled()) LOG.debug("Searching for computer local addresses");
            Enumeration<NetworkInterface> enumeration = NetworkInterface.getNetworkInterfaces();
            while (enumeration.hasMoreElements()) {
                NetworkInterface networkInterface = enumeration.nextElement();
                Enumeration<InetAddress> inetAddresses = networkInterface.getInetAddresses();
                while (inetAddresses.hasMoreElements()) {
                    InetAddress address = inetAddresses.nextElement();
                    localAddresses.add(address.getHostAddress());
                }
            }
            if (LOG.isInfoEnabled()) LOG.info("Found local addresses: " + localAddresses);
        } catch (SocketException e) {
            LOG.warn("Cannot determine local host addresses. Connections from local computer made by non-loopback IP address will be counted for license limit.", e);
        }
    }

    public static LicenseCounter getInstance()
    {
        return INSTANCE;
    }

    public synchronized void setMaxClients(int maxClients)
    {
        this.maxClients = maxClients;
    }

    public synchronized void checkHostCount(String hostAddr) throws LicenseLimitException
    {
        //Не учитываем соединения с локальных адресов
        if (localAddresses.contains(hostAddr)) return;
        ensureTimer();
        if (mapHostAccess.size() >= maxClients && !mapHostAccess.containsKey(hostAddr)) {
            StringBuilder message = new StringBuilder("Превышено максимальное количество рабочих мест. Лицензионное ограничение: " + maxClients + ".\n");
            message.append("Активные рабочие места:\n");
            Set<String> addresses = new TreeSet<String>(mapHostAccess.keySet());
            for (String addr : addresses) {
                message.append(addr);
                message.append(", время последней активности: ");
                message.append(License.DATE_FORMAT.format(new Date(mapHostAccess.get(addr))));
                message.append("\n");
            }
            throw new LicenseLimitException(message.toString());
        }
        mapHostAccess.put(hostAddr, System.currentTimeMillis());
    }

    private synchronized void onTimer()
    {
        long currentTime = System.currentTimeMillis();
        for (String addr : new HashSet<String>(mapHostAccess.keySet())) {
            if (currentTime - mapHostAccess.get(addr) >= ACCESS_TIMEOUT) {
                mapHostAccess.remove(addr);
            }
        }
    }

    private synchronized void ensureTimer()
    {
        if (cleanTask != null)
            return;

        ThreadFactory daemonsFactory = new ThreadFactory()
        {

            public Thread newThread(Runnable r)
            {
                Thread thread = new Thread(r);
                thread.setDaemon(true);
                return thread;
            }
        };

        ScheduledExecutorService scheduler = Executors.newScheduledThreadPool(1, daemonsFactory);

        cleanTask = scheduler.scheduleAtFixedRate(new Runnable()
        {
            public void run()
            {
                onTimer();
            }
        }, ACCESS_CHECK_DELAY, ACCESS_CHECK_DELAY, TimeUnit.MILLISECONDS);
    }
}
