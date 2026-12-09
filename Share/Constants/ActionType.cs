using System;
using System.Collections.Generic;
using System.Text;

namespace Share.Constants
{
    public static class ActionType
    {
        public const string LOGIN = "01";
        public const string LOGIN_ERR = "00";
        public const string LOGOUT = "02";
        public const string ADD = "03";
        public const string EDIT = "04";
        public const string DELETE = "05";
        public const string ACTIONS = "06";
        public const string DELET_LOG = "07";
        public const string ERR_LOG = "08";
        public const string ERR = "09";
        public const string ADD_ERR = "10";
        public const string EDIT_ERR = "11";
        public const string UPSERT = "12";
        public const string UPSERT_ERR = "13";
        public const string DELETE_ERR = "14";
        
    }
    public enum LoggingType
    {
        none,
        log,
        dbLog,
        elasticsearch,
        Typesense,
        Meilisearch
    }
}
