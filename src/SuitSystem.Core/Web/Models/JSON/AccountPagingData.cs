using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class AccountPagingData
    {
        public List<string> List { get; set; } = new List<string>();
        public int TotalCount => List.Count;
        public DateTime CreateDate { get; set; } = DateTime.Now;
    }
}