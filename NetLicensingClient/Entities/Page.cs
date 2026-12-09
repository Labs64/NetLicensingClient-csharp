using System;
using System.Collections.Generic;

namespace NetLicensingClient.Entities
{
    /// <summary>
    /// One page of a list result, with the paging information the API returns.
    /// Request a page with the filter, for example <c>page=0;items=50</c>.
    /// </summary>
    public class Page<T> : List<T>
    {
        /// <summary>Index of this page, starting at 0.</summary>
        public int pageNumber { get; private set; }

        /// <summary>Number of items on this page.</summary>
        public int itemsNumber { get; private set; }

        /// <summary>Number of pages.</summary>
        public int totalPages { get; private set; }

        /// <summary>Number of items on all pages.</summary>
        public int totalItems { get; private set; }

        /// <summary>True if there is a page after this one.</summary>
        public bool hasNext { get; private set; }

        internal Page(IEnumerable<T> items, netlicensingItems paging) : base(items)
        {
            pageNumber = parse(paging?.pagenumber, 0);
            itemsNumber = parse(paging?.itemsnumber, Count);
            totalPages = parse(paging?.totalpages, 1);
            totalItems = parse(paging?.totalitems, Count);
            hasNext = "true".Equals(paging?.hasnext, StringComparison.OrdinalIgnoreCase);
        }

        private static int parse(String value, int fallback)
        {
            return int.TryParse(value, out int result) ? result : fallback;
        }
    }
}
