using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Xtream.Client.XtreamConnectionInfo;

namespace Xtream.Client
{
    public class XtreamClient : IXtreamClient, IDisposable
    {
        private readonly IXtreamReader _xtreamReader;
        private const string DefaultRegexXtreamUrl = @"^(?<host>(?:https?://(?:.*)(:(?:\d{2,5}))?))/get\.php\?username=(?<username>.*)&password=(?<password>\w*)";

        /// <summary>
        /// Gets the <see cref="ConnectionInfo"/> created from the connection factory.
        /// </summary>
        /// <remarks>
        /// Available only when the client is created with an <see cref="IXtConnectionFactory"/>; otherwise <c>null</c>.
        /// </remarks>
        public ConnectionInfo Connection { get; }

        /// <summary>
        /// Using default json reader
        /// </summary>
        /// <param name="httpClientFactory"></param>
        public XtreamClient(IHttpClientFactory httpClientFactory)
        {
            _xtreamReader = new XtreamJsonReader(httpClientFactory);
        }

        /// <summary>
        /// Using default json reader and the provided connection factory.
        /// </summary>
        /// <param name="httpClientFactory">The HTTP client factory used to create HttpClient instances.</param>
        /// <param name="connectionFactory">The connection factory used to create the <see cref="ConnectionInfo"/>.</param>
        public XtreamClient(IHttpClientFactory httpClientFactory, IXtConnectionFactory connectionFactory)
        {
            _xtreamReader = new XtreamJsonReader(httpClientFactory);
            Connection = connectionFactory.Create();
        }

        public XtreamClient(IXtreamReader xtreamReader)
        {
            _xtreamReader = xtreamReader;
        }

        public Task<PlayerApi> GetUserAndServerInfoAsync(ConnectionInfo connectionInfo, CancellationToken cancellationToken) =>
            _xtreamReader.GetFromApi<PlayerApi>(connectionInfo, XtreamApiEnum.Player_Api, cancellationToken);

        public Task<XtreamPanel> GetPanelAsync(ConnectionInfo connectionInfo, CancellationToken cancellationToken) =>
             _xtreamReader.GetFromApi<XtreamPanel>(connectionInfo, XtreamApiEnum.Panel_Api, cancellationToken);

        public Task<List<Channels>> GetVodStreamsAsync(ConnectionInfo connectionInfo, CancellationToken cancellationToken) =>
             _xtreamReader.GetFromApi<List<Channels>>(connectionInfo, XtreamApiEnum.VOD_Streams, cancellationToken);

        public Task<List<Channels>> GetLiveStreamsAsync(ConnectionInfo connectionInfo, CancellationToken cancellationToken) =>
             _xtreamReader.GetFromApi<List<Channels>>(connectionInfo, XtreamApiEnum.LiveStreams, cancellationToken);

        public Task<List<Channels>> GetLiveStreamsByCategoriesAsync(ConnectionInfo connectionInfo, string categoryId, CancellationToken cancellationToken) =>
             _xtreamReader.GetFromApi<List<Channels>>(connectionInfo, XtreamApiEnum.LiveStreamsByCategories, cancellationToken, categoryId);

        public Task<List<Live>> GetLiveCategoriesAsync(ConnectionInfo connectionInfo, CancellationToken cancellationToken) =>
             _xtreamReader.GetFromApi<List<Live>>(connectionInfo, XtreamApiEnum.LiveCategories, cancellationToken);

        public Task<List<Epg_Listings>> GetAllEpgAsync(ConnectionInfo connectionInfo, CancellationToken cancellationToken) =>
             _xtreamReader.GetFromApi<List<Epg_Listings>>(connectionInfo, XtreamApiEnum.AllEpg, cancellationToken);

        public Task<List<Epg_Listings>> GetShortEpgForStreamAsync(ConnectionInfo connectionInfo, string streamId, CancellationToken cancellationToken) =>
            _xtreamReader.GetFromApi<List<Epg_Listings>>(connectionInfo, XtreamApiEnum.ShortEpgForStream, cancellationToken, streamId);

        public Task<PlayerApi> GetXmltvAsync(ConnectionInfo connectionInfo, CancellationToken cancellationToken) =>
             _xtreamReader.GetFromApi<PlayerApi>(connectionInfo, XtreamApiEnum.Xmltv, cancellationToken);

        public static bool IsXtreamPlaylist(string playlistUrl, string xtreamUrlPattern = DefaultRegexXtreamUrl) =>
            Regex.Match(playlistUrl, xtreamUrlPattern, RegexOptions.ExplicitCapture | RegexOptions.IgnoreCase).Success;

        public void Dispose()
        {
            _xtreamReader?.Dispose();
        }

    }
}
