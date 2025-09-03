namespace Nebula.EAP.EC3I.WebApi.Exceptions
{
    /// <summary>
    /// 
    /// </summary>
    #pragma warning disable S3925
    public abstract class BaseException : System.Exception
    {
        /// <summary>
        /// 
        /// </summary>
        protected BaseException() : base() { }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        protected BaseException(string message) : this(message, null) { }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="baseException"></param>
        protected BaseException(string message, System.Exception baseException) : base(message, baseException) { }
    }
}
