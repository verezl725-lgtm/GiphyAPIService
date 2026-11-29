# GiphyAPIService

In order to test this project you need to run it via F5 ("Debug->Start Debugging")
There are 2 web api:

1. https://localhost:7014/api/Giphy/TrendingGifs - to get the trending gifs.
2. https://localhost:7014/api/Giphy/SearchAndFetch?term=dog to search and fetch gifs (e.g. for the search term dog).

For simplicity I only run paging on each query for a total of 100 gifs (4 queries top) 
Cache is implemented via ConcurrentDictionary and with the Lazy . The key is constructed to reflect a unique query (also for the case of trending gifs)
Naturally, in a production environment having multiple pods one will use either a database or Redis key value storage.
In the case of this demo solution whenever you stop the debug , the cache is cleared.
Note that in this demo we ignore the fact that the cache is getting larger (for instance we don't clear cached results of yesterday trending gifs).

Note that pagination could be done more efficiently (e.g. running the paging requests of a specific query in "parallel" using Task.WhenAll).