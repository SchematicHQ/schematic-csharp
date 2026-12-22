namespace SchematicHQ.Client;

public partial interface IBillingClient
{
    WithRawResponseTask<ListCouponsResponse> ListCouponsAsync(
        ListCouponsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpsertBillingCouponResponse> UpsertBillingCouponAsync(
        CreateCouponRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<DeleteBillingCouponResponse> DeleteBillingCouponAsync(
        string billingId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<DeleteBillingCustomerResponse> DeleteBillingCustomerAsync(
        string billingId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpsertBillingCustomerResponse> UpsertBillingCustomerAsync(
        CreateBillingCustomerRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ListCustomersWithSubscriptionsResponse> ListCustomersWithSubscriptionsAsync(
        ListCustomersWithSubscriptionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<CountCustomersResponse> CountCustomersAsync(
        CountCustomersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ListDiscountsResponse> ListDiscountsAsync(
        ListDiscountsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<CreateDiscountResponse> CreateDiscountAsync(
        UpsertDiscountRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<GetDiscountResponse> GetDiscountAsync(
        string discountId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpdateDiscountResponse> UpdateDiscountAsync(
        string discountId,
        UpsertDiscountRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ArchiveDiscountResponse> ArchiveDiscountAsync(
        string discountId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<GetDiscountUsageResponse> GetDiscountUsageAsync(
        string discountId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<CountDiscountsResponse> CountDiscountsAsync(
        CountDiscountsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ListInvoicesResponse> ListInvoicesAsync(
        ListInvoicesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpsertInvoiceResponse> UpsertInvoiceAsync(
        CreateInvoiceRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<DeleteBillingInvoiceResponse> DeleteBillingInvoiceAsync(
        string billingId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ListMetersResponse> ListMetersAsync(
        ListMetersRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpsertBillingMeterResponse> UpsertBillingMeterAsync(
        CreateMeterRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ListPaymentMethodsResponse> ListPaymentMethodsAsync(
        ListPaymentMethodsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpsertPaymentMethodResponse> UpsertPaymentMethodAsync(
        CreatePaymentMethodRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<DeletePaymentMethodByExternalIdResponse> DeletePaymentMethodByExternalIdAsync(
        string billingId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ListBillingPricesResponse> ListBillingPricesAsync(
        ListBillingPricesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpsertBillingPriceResponse> UpsertBillingPriceAsync(
        CreateBillingPriceRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<DeleteBillingProductResponse> DeleteBillingProductAsync(
        string billingId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ListBillingProductPricesResponse> ListBillingProductPricesAsync(
        ListBillingProductPricesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<DeleteProductPriceResponse> DeleteProductPriceAsync(
        string billingId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpsertBillingProductResponse> UpsertBillingProductAsync(
        CreateBillingProductRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ListBillingProductsResponse> ListBillingProductsAsync(
        ListBillingProductsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<CountBillingProductsResponse> CountBillingProductsAsync(
        CountBillingProductsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ListCompanyBillingProfilesResponse> ListCompanyBillingProfilesAsync(
        ListCompanyBillingProfilesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpdateCompanyBillingProfileResponse> UpdateCompanyBillingProfileAsync(
        string billingProfileId,
        UpdateCompanyBillingProfileRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<GetCompanyContractResponse> GetCompanyContractAsync(
        string billingProfileId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<global::System.IO.Stream> DownloadContractDocumentAsync(
        string billingProfileId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UploadContractDocumentResponse> UploadContractDocumentAsync(
        string billingProfileId,
        UploadContractDocumentRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<DeleteContractDocumentResponse> DeleteContractDocumentAsync(
        string billingProfileId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<GetBillingSettingsResponse> GetBillingSettingsAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpdateBillingSettingsResponse> UpdateBillingSettingsAsync(
        UpdateBillingSettingsRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpsertBillingSubscriptionResponse> UpsertBillingSubscriptionAsync(
        CreateBillingSubscriptionRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<GetCompanyNativeSubscriptionResponse> GetCompanyNativeSubscriptionAsync(
        string companyId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ApplyCompanyDiscountResponse> ApplyCompanyDiscountAsync(
        string companyId,
        ApplyDiscountRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask EndAppliedDiscountAsync(
        string companyId,
        string appliedDiscountId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<MoveToDefaultPlanResponse> MoveToDefaultPlanAsync(
        string companyId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<MoveStripeToDefaultPlanResponse> MoveStripeToDefaultPlanAsync(
        string companyId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<GetCompanyTrialResponse> GetCompanyTrialAsync(
        string companyId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<StartCompanyTrialResponse> StartCompanyTrialAsync(
        string companyId,
        StartCompanyTrialRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpdateCompanyTrialResponse> UpdateCompanyTrialAsync(
        string companyId,
        UpdateCompanyTrialRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ConvertCompanyTrialResponse> ConvertCompanyTrialAsync(
        string companyId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<EndCompanyTrialResponse> EndCompanyTrialAsync(
        string companyId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<GetCompanyUpcomingInvoicesResponse> GetCompanyUpcomingInvoicesAsync(
        string companyId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ListBillingInvoicesResponse> ListBillingInvoicesAsync(
        ListBillingInvoicesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<GetBillingInvoiceResponse> GetBillingInvoiceAsync(
        string invoiceId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ChargeNativeInvoiceResponse> ChargeNativeInvoiceAsync(
        string invoiceId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<global::System.IO.Stream> ExportNativeInvoiceAsync(
        string invoiceId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<FinalizeNativeInvoiceResponse> FinalizeNativeInvoiceAsync(
        string invoiceId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ReissueNativeInvoiceLinkResponse> ReissueNativeInvoiceLinkAsync(
        string invoiceId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<RevokeNativeInvoiceLinkResponse> RevokeNativeInvoiceLinkAsync(
        string invoiceId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<MarkBillingInvoicePaidResponse> MarkBillingInvoicePaidAsync(
        string invoiceId,
        MarkInvoicePaidRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<UpdateInvoicePaymentOptionsResponse> UpdateInvoicePaymentOptionsAsync(
        string invoiceId,
        UpdateInvoicePaymentOptionsRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<global::System.IO.Stream> DownloadNativeInvoicePdfAsync(
        string invoiceId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<VoidNativeInvoiceResponse> VoidNativeInvoiceAsync(
        string invoiceId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<VoidAndReissueInvoiceResponse> VoidAndReissueInvoiceAsync(
        string invoiceId,
        VoidAndReissueInvoiceRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<CountBillingInvoicesResponse> CountBillingInvoicesAsync(
        CountBillingInvoicesRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
