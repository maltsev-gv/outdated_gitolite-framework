package resto.framework.core;

import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.util.concurrent.ExecutionException;
import java.util.List;

public class RestoException
    extends RuntimeException
{
    public RestoException()
    {
    }

    public RestoException(String message)
    {
        super(message);
    }

    public RestoException(String message, Throwable cause)
    {
        super(message, cause);
    }

    public RestoException(Throwable cause)
    {
        super(cause);
    }

    /**
     * @param t Исходное исключение.
     * @return RuntimeException. Для исключения берется тот cause, который сохраняет информативность,
     *   и, при необходимости, дополнительно заворачивается в RestoException.
     */
    public static RuntimeException rethrow(Throwable t)
    {
        t = getCause(t);

        if (t instanceof Error) {
            throw (Error) t;
        } else if (t instanceof RuntimeException) {
            return (RuntimeException) t;
        } else {
            WrapUnchecked.thr.set(t);
            try {
                WrapUnchecked.class.newInstance();
            } catch (InstantiationException e) {
                throw new RestoException(e);
            } catch (IllegalAccessException e) {
                throw new RestoException(e);
            }
        }
        // never get here
        return new RuntimeException("Cannot get here ", t);
    }

    /**
     * Убирает завертки исключения, не несущие существенной информации.
     * @return Базовое исключение.
     * @param t Исходное исключение.
     */
    public static Throwable getCause(Throwable t)
    {
        while (t instanceof ExecutionException || t instanceof InvocationTargetException) {
            t = t.getCause();
        }

        Throwable cause = t;
        if (t.getCause() != null) {
            cause = t.getCause();
        }

        //Workaround for old exception wrapping style (like in clases within javax.xml.parsers)
        try {
            Method mGetExc = t.getClass().getMethod("getException");
            Throwable exc = (Throwable) mGetExc.invoke(t);
            if (exc != null) cause = exc;
        } catch (Exception e) {
            //do nothing
        }

        if (cause == t || (t.getMessage() != null && !t.getMessage().equals(cause.getMessage()))) {
            return t;
        }

        return cause;
    }

    public static class WrapUnchecked
    {
        private static ThreadLocal<Throwable> thr = new ThreadLocal<Throwable>();

        public WrapUnchecked()
                throws Throwable
        {
            throw thr.get();
        }
    }
}
