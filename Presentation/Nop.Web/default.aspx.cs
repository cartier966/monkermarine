using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Mvc;
using HtmlAgilityPack;
using HapCss;


namespace Nop.Web
{
    public partial class _default : System.Web.UI.Page
    {
       
       
        protected void Page_Load(object sender, EventArgs e)
        {
           /* string url = urlTxt.Text;
            string exception = excptionTxt.Text;
            var web = new HtmlWeb();
            var doc = web.Load(url);
            IList<HtmlNode> nodes = doc.QuerySelectorAll("div.thumb > ul > li > div.prodDesc a");
            foreach (var node in nodes)
            {
                var weby = new HtmlWeb();
                var itemdoc = weby.Load("https://www.greenlinehose.com/" + node.Attributes["href"].Value);
                var partNods = itemdoc.DocumentNode.QuerySelectorAll("div.product-form input").Where(c => c.Attributes["name"] != null).ToDictionary(x => x.Attributes["name"].Value.ToLower(), x => x);
                if (partNods.ContainsKey("addpnum0"))
                {

                }
            }*/
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string url = urlTxt.Text;
            string exception = excptionTxt.Text;
            var web = new HtmlWeb();
            var doc = web.Load(url);
            IList<HtmlNode> nodes = doc.QuerySelectorAll("div.thumb > ul > li > div.prodDesc a");
            ProductScrapeHelper psh = new ProductScrapeHelper();
            Char delimiter = ';';
            var smallSizes = smallSize.Text.Split(delimiter).ToList();
            var bigSizes = bigSize.Text.Split(delimiter).ToList();
            int productCount = psh.ScrapeProducts2(nodes, exception, smallSizes, bigSizes, smalllabel.Text, biglabel.Text, unitlabel.Text);
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
               ProductScrapeHelper psh = new ProductScrapeHelper();

            int productCount = psh.fixUrls();
        }
    }
}