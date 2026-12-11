namespace SchematicHQ.Client;

public partial interface IPlansClient
{
    WithRawResponseTask<UpdateCompanyPlansResponse> UpdateCompanyPlansAsync(
        string companyId,
        UpdateCompanyPlansRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ListCustomPlanBillingsResponse> ListCustomPlanBillingsAsync(
        ListCustomPlanBillingsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<CancelScheduledCustomPlanBillingResponse> CancelScheduledCustomPlanBillingAsync(
        string customPlanBillingId,
        Dictionary<string, object?> request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<MarkCustomPlanBillingPaidResponse> MarkCustomPlanBillingPaidAsync(
        string customPlanBillingId,
        Dictionary<string, object?> request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<RetryCustomPlanBillingResponse> RetryCustomPlanBillingAsync(
        string customPlanBillingId,
        RetryCustomPlanBillingRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<CreateCustomPlanResponse> CreateCustomPlanAsync(
        CreateCustomPlanRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ListPlansResponse> ListPlansAsync(
        ListPlansRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<CreatePlanResponse> CreatePlanAsync(
        CreatePlanRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<GetPlanResponse> GetPlanAsync(
        string planId,
        GetPlanRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpdatePlanResponse> UpdatePlanAsync(
        string planId,
        UpdatePlanRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<DeletePlanResponse> DeletePlanAsync(
        string planId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpsertBillingProductPlanResponse> UpsertBillingProductPlanAsync(
        string planId,
        UpsertBillingProductRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpsertPlanForBillingProductResponse> UpsertPlanForBillingProductAsync(
        CreateBillingLinkedPlanRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ListBillingProductMatchCompaniesResponse> ListBillingProductMatchCompaniesAsync(
        ListBillingProductMatchCompaniesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<CountBillingProductMatchCompaniesResponse> CountBillingProductMatchCompaniesAsync(
        CountBillingProductMatchCompaniesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<CountPlansResponse> CountPlansAsync(
        CountPlansRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ListPlanIssuesResponse> ListPlanIssuesAsync(
        ListPlanIssuesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<DeletePlanVersionResponse> DeletePlanVersionAsync(
        string planVersionId,
        DeletePlanVersionRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<GetPlanVersionDiffResponse> GetPlanVersionDiffAsync(
        string planVersionId,
        GetPlanVersionDiffRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<PreviewNativePublishResponse> PreviewNativePublishAsync(
        string planVersionId,
        PublishPlanVersionRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<PublishPlanVersionResponse> PublishPlanVersionAsync(
        string planVersionId,
        PublishPlanVersionRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<PreviewPublishPlanVersionResponse> PreviewPublishPlanVersionAsync(
        string planVersionId,
        PublishPlanVersionRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
