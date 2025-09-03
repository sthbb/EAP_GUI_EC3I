
namespace Nebula.EAP.EC3I.WebApi.Exceptions
{
    /// <summary>
    /// 
    /// </summary>
    #pragma warning disable S3925
    public class EESMessageException : BaseException
    {
        /// <summary>
        /// Set or get message-key which was sent
        /// </summary>
        public string MessageKey { get; set; }

        /// <summary>
        /// Set or get label-key
        /// </summary>
        public string LabelKey { get; set; }

        /// <summary>
        /// Set or get message-caption-key received from the server
        /// </summary>
        public string MessageCaptionKey { get; set; }

        /// <summary>
        /// Set or get message-body received from the server.
        /// </summary>
        public string MessageBody { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public EESMessageException() : this(null, null) { }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public EESMessageException(string message) : this(message, null) { }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="ex"></param>
        public EESMessageException(string message, System.Exception ex) : base(message, ex) { }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="ex"></param>
        /// <param name="messageKey"></param>
        /// <param name="messageBody"></param>
        public EESMessageException(string message, System.Exception ex, string messageKey, string messageBody)
            : this(message, ex)
        {
            this.MessageKey = messageKey;
            this.MessageBody = messageBody;
        }
    }
}
