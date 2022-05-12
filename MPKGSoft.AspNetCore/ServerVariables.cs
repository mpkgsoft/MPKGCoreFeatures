namespace MPKGSoft.AspNetCore
{
    public class ServerVariables
    {
        public static IList<string> Keys = new List<string>()
        {
            "ALL_HTTP",
            "ALL_RAW",
            "APPL_MD_PATH",
            "APPL_PHYSICAL_PATH",
            "AUTH_PASSWORD",
            "AUTH_TYPE",
            "AUTH_USER",
            "CERT_COOKIE",
            "CERT_FLAGS",
            "CERT_ISSUER",
            "CERT_KEYSIZE",
            "CERT_SECRETKEYSIZE",
            "CERT_SERIALNUMBER",
            "CERT_SERVER_ISSUER",
            "CERT_SERVER_SUBJECT",
            "CERT_SUBJECT",
            "CONTENT_LENGTH",
            "CONTENT_TYPE",
            "GATEWAY_INTERFACE",
            "HTTP_<HeaderName>",
            "HTTP_ACCEPT",
            "HTTP_ACCEPT_LANGUAGE",
            "HTTP_COOKIE",
            "HTTP_REFERER",
            "HTTP_USER_AGENT",
            "HTTPS",
            "HTTPS_KEYSIZE",
            "HTTPS_SECRETKEYSIZE",
            "HTTPS_SERVER_ISSUER",
            "HTTPS_SERVER_SUBJECT",
            "INSTANCE_ID",
            "INSTANCE_META_PATH",
            "LOCAL_ADDR",
            "LOGON_USER",
            "PATH_INFO",
            "PATH_TRANSLATED",
            "QUERY_STRING",
            "REMOTE_ADDR",
            "REMOTE_HOST",
            "REMOTE_USER",
            "REQUEST_METHOD",
            "SCRIPT_NAME",
            "SERVER_NAME",
            "SERVER_PORT",
            "SERVER_PORT_SECURE",
            "SERVER_PROTOCOL",
            "SERVER_SOFTWARE",
            "URL"
        };

        const string ALL_HTTP = "ALL_HTTP";
        const string ALL_RAW = "ALL_RAW";
        const string APPL_MD_PATH = "APPL_MD_PATH";
        const string APPL_PHYSICAL_PATH = "APPL_PHYSICAL_PATH";
        const string AUTH_PASSWORD = "AUTH_PASSWORD";
        const string AUTH_TYPE = "AUTH_TYPE";
        const string AUTH_USER = "AUTH_USER";
        const string CERT_COOKIE = "CERT_COOKIE";
        const string CERT_FLAGS = "CERT_FLAGS";
        const string CERT_ISSUER = "CERT_ISSUER";
        const string CERT_KEYSIZE = "CERT_KEYSIZE";
        const string CERT_SECRETKEYSIZE = "CERT_SECRETKEYSIZE";
        const string CERT_SERIALNUMBER = "CERT_SERIALNUMBER";
        const string CERT_SERVER_ISSUER = "CERT_SERVER_ISSUER";
        const string CERT_SERVER_SUBJECT = "CERT_SERVER_SUBJECT";
        const string CERT_SUBJECT = "CERT_SUBJECT";
        const string CONTENT_LENGTH = "CONTENT_LENGTH";
        const string CONTENT_TYPE = "CONTENT_TYPE";
        const string GATEWAY_INTERFACE = "GATEWAY_INTERFACE";
        //const string HTTP_<HeaderName>	="HTTP_<HeaderName>";
        const string HTTP_ACCEPT = "HTTP_ACCEPT";
        const string HTTP_ACCEPT_LANGUAGE = "HTTP_ACCEPT_LANGUAGE";
        const string HTTP_COOKIE = "HTTP_COOKIE";
        const string HTTP_REFERER = "HTTP_REFERER";
        const string HTTP_USER_AGENT = "HTTP_USER_AGENT";
        const string HTTPS = "HTTPS";
        const string HTTPS_KEYSIZE = "HTTPS_KEYSIZE";
        const string HTTPS_SECRETKEYSIZE = "HTTPS_SECRETKEYSIZE";
        const string HTTPS_SERVER_ISSUER = "HTTPS_SERVER_ISSUER";
        const string HTTPS_SERVER_SUBJECT = "HTTPS_SERVER_SUBJECT";
        const string INSTANCE_ID = "INSTANCE_ID";
        const string INSTANCE_META_PATH = "INSTANCE_META_PATH";
        const string LOCAL_ADDR = "LOCAL_ADDR";
        const string LOGON_USER = "LOGON_USER";
        const string PATH_INFO = "PATH_INFO";
        const string PATH_TRANSLATED = "PATH_TRANSLATED";
        const string QUERY_STRING = "QUERY_STRING";
        const string REMOTE_ADDR = "REMOTE_ADDR";
        const string REMOTE_HOST = "REMOTE_HOST";
        const string REMOTE_USER = "REMOTE_USER";
        const string REQUEST_METHOD = "REQUEST_METHOD";
        const string SCRIPT_NAME = "SCRIPT_NAME";
        const string SERVER_NAME = "SERVER_NAME";
        const string SERVER_PORT = "SERVER_PORT";
        const string SERVER_PORT_SECURE = "SERVER_PORT_SECURE";
        const string SERVER_PROTOCOL = "SERVER_PROTOCOL";
        const string SERVER_SOFTWARE = "SERVER_SOFTWARE";
        const string URL = "URL";

    }
}
