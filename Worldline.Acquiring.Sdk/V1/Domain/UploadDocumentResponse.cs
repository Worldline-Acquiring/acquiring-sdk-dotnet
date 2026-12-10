/*
 * This file was automatically generated.
 */
namespace Worldline.Acquiring.Sdk.V1.Domain
{
    public class UploadDocumentResponse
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
        /// The unique Worldline identifier for the request that resulted in this response.
        /// </summary>
        public string RequestId { get; set; }
    }
}
