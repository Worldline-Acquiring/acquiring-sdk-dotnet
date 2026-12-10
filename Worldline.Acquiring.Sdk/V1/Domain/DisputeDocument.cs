/*
 * This file was automatically generated.
 */
namespace Worldline.Acquiring.Sdk.V1.Domain
{
    public class DisputeDocument
    {
        /// <summary>
        /// The identifier of a document related to the dispute case.
        /// <p />
        /// The identifier changes once the document is linked to a dispute:
        /// <list type="bullet">
        ///   <item><description>When you upload a document, we return a temporary identifier. Use it only in the
        /// <c>documentIds</c> of <a href="#operation/submitEvidence">Submit Evidence</a>.</description></item>
        ///   <item><description>After the evidence is submitted, the document gets a permanent identifier. This identifier is shown in the dispute's
        /// entries and is the one you use with <a href="#operation/getDisputeDocument">Retrieve Dispute Document</a>.
        /// The temporary identifier can no longer be used.</description></item>
        /// </list>
        /// </summary>
        public string DocumentId { get; set; }

        /// <summary>
        /// The name of the file submitted as evidence for the dispute case, if applicable.
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// The MIME type of the file submitted as evidence for the dispute case, if applicable.
        /// <p />
        /// Possible values are:
        /// <list type="bullet">
        ///   <item><description><c>application/pdf</c></description></item>
        ///   <item><description><c>image/jpeg</c></description></item>
        ///   <item><description><c>image/jpg</c></description></item>
        ///   <item><description><c>image/png</c></description></item>
        /// </list>
        /// </summary>
        public string MimeType { get; set; }
    }
}
