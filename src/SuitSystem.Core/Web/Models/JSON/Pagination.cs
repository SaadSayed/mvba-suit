using System;

namespace SuitSystem.Core.Web.Models.JSON
{
    [TypeGen.Core.TypeAnnotations.ExportTsInterface]
    public class Pagination
    {
        /// <summary>
        ///  1-based, zero means no results
        /// </summary>
        public int CurrentPage { get; set; }
        public int TotalPages => (int)Math.Ceiling((decimal)TotalItems / ItemsPerPage);
        public int ItemsPerPage { get; set; }
        public int TotalItems { get; set; }
    }
}