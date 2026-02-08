namespace CScraperSkeleton;

internal class Program
{
    static string[] urls = [
        @"https://www.emag.bg/slushalki-sony-wh-1000xm4-wireless-bluetooth-noise-canceling-avtonomija-30-chasa-mikrofon-cheren-wh1000xm4b-ce7/pd/D56TF3MBM/"
        ];

    static List<decimal> prices = new List<decimal>();

    static void ScraperWorker(object objParam)
    {
        string url = (string)objParam;

        //Now you follow. 
        //1. Download the html page of the url.
        // (Don't forget to protect against possible exceptions; with the Web, they are very, very possible.
        try
        {
            // ...
        }
        catch
        {

        }

        //2. Now find the price there ...
        //...
        decimal price = 99.99m;

        //3. Add the price to the list.
        lock(prices)
        {
            prices.Add(price);
        }
    }

    static void Main(string[] args)
    {
        //1. Create threads
        Thread[] threads = urls.Select(url => new Thread(ScraperWorker)).ToArray();

        //2. Start threads
        for (int i = 0; i < threads.Length; i++)
        {
            threads[i].Start(urls[i]);
        }

        //3. Wait for the threads...
        foreach (Thread thread in threads) { thread.Join(); }

        //4. Print the results here...
    }
}
