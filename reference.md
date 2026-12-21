# Reference
<details><summary><code>client.<a href="/src/SchematicHQ.Client/Schematic.cs">GetCreditLedgerAsync</a>() -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.GetCreditLedgerAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## accounts
<details><summary><code>client.Accounts.<a href="/src/SchematicHQ.Client/Accounts/AccountsClient.cs">ListAccountMembersAsync</a>(ListAccountMembersRequest { ... }) -> WithRawResponseTask&lt;ListAccountMembersResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.ListAccountMembersAsync(
    new ListAccountMembersRequest
    {
        Ids = new List<string>() { "ids" },
        Q = "q",
        Role = AccountMemberRole.Admin,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListAccountMembersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/SchematicHQ.Client/Accounts/AccountsClient.cs">GetAccountMemberAsync</a>(accountMemberId) -> WithRawResponseTask&lt;GetAccountMemberResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.GetAccountMemberAsync("account_member_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**accountMemberId:** `string` — account_member_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/SchematicHQ.Client/Accounts/AccountsClient.cs">CountAccountMembersAsync</a>(CountAccountMembersRequest { ... }) -> WithRawResponseTask&lt;CountAccountMembersResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.CountAccountMembersAsync(
    new CountAccountMembersRequest
    {
        Ids = new List<string>() { "ids" },
        Q = "q",
        Role = AccountMemberRole.Admin,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountAccountMembersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/SchematicHQ.Client/Accounts/AccountsClient.cs">ListApiKeysAsync</a>(ListApiKeysRequest { ... }) -> WithRawResponseTask&lt;ListApiKeysResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.ListApiKeysAsync(
    new ListApiKeysRequest
    {
        EnvironmentId = "environment_id",
        RequireEnvironment = true,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListApiKeysRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/SchematicHQ.Client/Accounts/AccountsClient.cs">GetApiKeyAsync</a>(apiKeyId) -> WithRawResponseTask&lt;GetApiKeyResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.GetApiKeyAsync("api_key_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**apiKeyId:** `string` — api_key_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/SchematicHQ.Client/Accounts/AccountsClient.cs">CountApiKeysAsync</a>(CountApiKeysRequest { ... }) -> WithRawResponseTask&lt;CountApiKeysResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.CountApiKeysAsync(
    new CountApiKeysRequest
    {
        EnvironmentId = "environment_id",
        RequireEnvironment = true,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountApiKeysRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/SchematicHQ.Client/Accounts/AccountsClient.cs">ListAuditLogsAsync</a>(ListAuditLogsRequest { ... }) -> WithRawResponseTask&lt;ListAuditLogsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.ListAuditLogsAsync(
    new ListAuditLogsRequest
    {
        ActorType = ActorType.ApiKey,
        CompanyId = "company_id",
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        EndUserId = "end_user_id",
        EnvironmentId = "environment_id",
        Q = "q",
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListAuditLogsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/SchematicHQ.Client/Accounts/AccountsClient.cs">GetAuditLogAsync</a>(auditLogId) -> WithRawResponseTask&lt;GetAuditLogResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.GetAuditLogAsync("audit_log_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**auditLogId:** `string` — audit_log_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/SchematicHQ.Client/Accounts/AccountsClient.cs">CountAuditLogsAsync</a>(CountAuditLogsRequest { ... }) -> WithRawResponseTask&lt;CountAuditLogsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.CountAuditLogsAsync(
    new CountAuditLogsRequest
    {
        ActorType = ActorType.ApiKey,
        CompanyId = "company_id",
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        EndUserId = "end_user_id",
        EnvironmentId = "environment_id",
        Q = "q",
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountAuditLogsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/SchematicHQ.Client/Accounts/AccountsClient.cs">ListEnvironmentsAsync</a>(ListEnvironmentsRequest { ... }) -> WithRawResponseTask&lt;ListEnvironmentsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.ListEnvironmentsAsync(
    new ListEnvironmentsRequest
    {
        Ids = new List<string>() { "ids" },
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListEnvironmentsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/SchematicHQ.Client/Accounts/AccountsClient.cs">GetEnvironmentAsync</a>(environmentId) -> WithRawResponseTask&lt;GetEnvironmentResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.GetEnvironmentAsync("environment_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**environmentId:** `string` — environment_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/SchematicHQ.Client/Accounts/AccountsClient.cs">GetOnboardingStateAsync</a>() -> WithRawResponseTask&lt;GetOnboardingStateResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.GetOnboardingStateAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/SchematicHQ.Client/Accounts/AccountsClient.cs">UpdateOnboardingStateAsync</a>(UpdateOnboardingStateRequestBody { ... }) -> WithRawResponseTask&lt;UpdateOnboardingStateResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.UpdateOnboardingStateAsync(new UpdateOnboardingStateRequestBody());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateOnboardingStateRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/SchematicHQ.Client/Accounts/AccountsClient.cs">QuickstartAsync</a>() -> WithRawResponseTask&lt;QuickstartResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.QuickstartAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Accounts.<a href="/src/SchematicHQ.Client/Accounts/AccountsClient.cs">GetWhoAmIAsync</a>() -> WithRawResponseTask&lt;GetWhoAmIResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accounts.GetWhoAmIAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## billing
<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ListCouponsAsync</a>(ListCouponsRequest { ... }) -> WithRawResponseTask&lt;ListCouponsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ListCouponsAsync(
    new ListCouponsRequest
    {
        IsActive = true,
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCouponsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">UpsertBillingCouponAsync</a>(CreateCouponRequestBody { ... }) -> WithRawResponseTask&lt;UpsertBillingCouponResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.UpsertBillingCouponAsync(
    new CreateCouponRequestBody
    {
        AmountOff = 1000000,
        Duration = "duration",
        DurationInMonths = 1000000,
        ExternalId = "external_id",
        MaxRedemptions = 1000000,
        Name = "name",
        PercentOff = 1.1,
        TimesRedeemed = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateCouponRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">DeleteBillingCouponAsync</a>(billingId) -> WithRawResponseTask&lt;DeleteBillingCouponResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.DeleteBillingCouponAsync("billing_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**billingId:** `string` — billing_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">DeleteBillingCustomerAsync</a>(billingId) -> WithRawResponseTask&lt;DeleteBillingCustomerResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.DeleteBillingCustomerAsync("billing_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**billingId:** `string` — billing_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">UpsertBillingCustomerAsync</a>(CreateBillingCustomerRequestBody { ... }) -> WithRawResponseTask&lt;UpsertBillingCustomerResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.UpsertBillingCustomerAsync(
    new CreateBillingCustomerRequestBody
    {
        Email = "email",
        ExternalId = "external_id",
        Meta = new Dictionary<string, string>() { { "key", "value" } },
        Name = "name",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateBillingCustomerRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ListCustomersWithSubscriptionsAsync</a>(ListCustomersWithSubscriptionsRequest { ... }) -> WithRawResponseTask&lt;ListCustomersWithSubscriptionsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ListCustomersWithSubscriptionsAsync(
    new ListCustomersWithSubscriptionsRequest
    {
        CompanyIds = new List<string>() { "company_ids" },
        Name = "name",
        ProviderType = BillingProviderType.Metronome,
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCustomersWithSubscriptionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">CountCustomersAsync</a>(CountCustomersRequest { ... }) -> WithRawResponseTask&lt;CountCustomersResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.CountCustomersAsync(
    new CountCustomersRequest
    {
        CompanyIds = new List<string>() { "company_ids" },
        Name = "name",
        ProviderType = BillingProviderType.Metronome,
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountCustomersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ListDiscountsAsync</a>(ListDiscountsRequest { ... }) -> WithRawResponseTask&lt;ListDiscountsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ListDiscountsAsync(
    new ListDiscountsRequest
    {
        Archived = true,
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListDiscountsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">CreateDiscountAsync</a>(UpsertDiscountRequestBody { ... }) -> WithRawResponseTask&lt;CreateDiscountResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.CreateDiscountAsync(
    new UpsertDiscountRequestBody
    {
        AppliesTo = DiscountTarget.Base,
        Duration = DiscountDuration.Forever,
        Kind = DiscountKind.Fixed,
        Name = "name",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpsertDiscountRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">GetDiscountAsync</a>(discountId) -> WithRawResponseTask&lt;GetDiscountResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.GetDiscountAsync("discount_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**discountId:** `string` — discount_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">UpdateDiscountAsync</a>(discountId, UpsertDiscountRequestBody { ... }) -> WithRawResponseTask&lt;UpdateDiscountResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.UpdateDiscountAsync(
    "discount_id",
    new UpsertDiscountRequestBody
    {
        AppliesTo = DiscountTarget.Base,
        Duration = DiscountDuration.Forever,
        Kind = DiscountKind.Fixed,
        Name = "name",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**discountId:** `string` — discount_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpsertDiscountRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ArchiveDiscountAsync</a>(discountId) -> WithRawResponseTask&lt;ArchiveDiscountResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ArchiveDiscountAsync("discount_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**discountId:** `string` — discount_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">GetDiscountUsageAsync</a>(discountId) -> WithRawResponseTask&lt;GetDiscountUsageResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.GetDiscountUsageAsync("discount_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**discountId:** `string` — discount_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">CountDiscountsAsync</a>(CountDiscountsRequest { ... }) -> WithRawResponseTask&lt;CountDiscountsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.CountDiscountsAsync(
    new CountDiscountsRequest
    {
        Archived = true,
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountDiscountsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ListInvoicesAsync</a>(ListInvoicesRequest { ... }) -> WithRawResponseTask&lt;ListInvoicesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ListInvoicesAsync(
    new ListInvoicesRequest
    {
        CompanyId = "company_id",
        CustomerExternalId = "customer_external_id",
        SubscriptionExternalId = "subscription_external_id",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListInvoicesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">UpsertInvoiceAsync</a>(CreateInvoiceRequestBody { ... }) -> WithRawResponseTask&lt;UpsertInvoiceResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.UpsertInvoiceAsync(
    new CreateInvoiceRequestBody
    {
        AmountDue = 1000000,
        AmountPaid = 1000000,
        AmountRemaining = 1000000,
        CollectionMethod = "collection_method",
        Currency = Currency.Aed,
        CustomerExternalId = "customer_external_id",
        Subtotal = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateInvoiceRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">DeleteBillingInvoiceAsync</a>(billingId) -> WithRawResponseTask&lt;DeleteBillingInvoiceResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.DeleteBillingInvoiceAsync("billing_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**billingId:** `string` — billing_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ListMetersAsync</a>(ListMetersRequest { ... }) -> WithRawResponseTask&lt;ListMetersResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ListMetersAsync(
    new ListMetersRequest
    {
        DisplayName = "display_name",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListMetersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">UpsertBillingMeterAsync</a>(CreateMeterRequestBody { ... }) -> WithRawResponseTask&lt;UpsertBillingMeterResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.UpsertBillingMeterAsync(
    new CreateMeterRequestBody
    {
        DisplayName = "display_name",
        EventName = "event_name",
        EventPayloadKey = "event_payload_key",
        ExternalId = "external_id",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateMeterRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ListPaymentMethodsAsync</a>(ListPaymentMethodsRequest { ... }) -> WithRawResponseTask&lt;ListPaymentMethodsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ListPaymentMethodsAsync(
    new ListPaymentMethodsRequest
    {
        CompanyId = "company_id",
        CustomerExternalId = "customer_external_id",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListPaymentMethodsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">UpsertPaymentMethodAsync</a>(CreatePaymentMethodRequestBody { ... }) -> WithRawResponseTask&lt;UpsertPaymentMethodResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.UpsertPaymentMethodAsync(
    new CreatePaymentMethodRequestBody
    {
        CustomerExternalId = "customer_external_id",
        ExternalId = "external_id",
        PaymentMethodType = "payment_method_type",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreatePaymentMethodRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">DeletePaymentMethodByExternalIdAsync</a>(billingId) -> WithRawResponseTask&lt;DeletePaymentMethodByExternalIdResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.DeletePaymentMethodByExternalIdAsync("billing_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**billingId:** `string` — billing_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ListBillingPricesAsync</a>(ListBillingPricesRequest { ... }) -> WithRawResponseTask&lt;ListBillingPricesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ListBillingPricesAsync(
    new ListBillingPricesRequest
    {
        Currency = Currency.Aed,
        ForInitialPlan = true,
        ForTrialExpiryPlan = true,
        Ids = new List<string>() { "ids" },
        Interval = "interval",
        IntervalCount = 1000000,
        IsActive = true,
        PlanVersionId = "plan_version_id",
        Price = 1000000,
        ProductId = "product_id",
        ProductIds = new List<string>() { "product_ids" },
        ProviderType = BillingProviderType.Metronome,
        Q = "q",
        TiersMode = BillingTiersMode.Graduated,
        UsageType = BillingPriceUsageType.Licensed,
        WithMeter = true,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListBillingPricesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">UpsertBillingPriceAsync</a>(CreateBillingPriceRequestBody { ... }) -> WithRawResponseTask&lt;UpsertBillingPriceResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.UpsertBillingPriceAsync(
    new CreateBillingPriceRequestBody
    {
        BillingScheme = BillingPriceScheme.PerUnit,
        Currency = Currency.Aed,
        ExternalAccountId = "external_account_id",
        Interval = "interval",
        IsActive = true,
        Price = 1000000,
        PriceExternalId = "price_external_id",
        PriceTiers = new List<CreateBillingPriceTierRequestBody>()
        {
            new CreateBillingPriceTierRequestBody { PriceExternalId = "price_external_id" },
        },
        ProductExternalId = "product_external_id",
        UsageType = BillingPriceUsageType.Licensed,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateBillingPriceRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">DeleteBillingProductAsync</a>(billingId) -> WithRawResponseTask&lt;DeleteBillingProductResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.DeleteBillingProductAsync("billing_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**billingId:** `string` — billing_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ListBillingProductPricesAsync</a>(ListBillingProductPricesRequest { ... }) -> WithRawResponseTask&lt;ListBillingProductPricesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ListBillingProductPricesAsync(
    new ListBillingProductPricesRequest
    {
        Currency = Currency.Aed,
        ForInitialPlan = true,
        ForTrialExpiryPlan = true,
        Ids = new List<string>() { "ids" },
        Interval = "interval",
        IntervalCount = 1000000,
        IsActive = true,
        PlanVersionId = "plan_version_id",
        Price = 1000000,
        ProductId = "product_id",
        ProductIds = new List<string>() { "product_ids" },
        ProviderType = BillingProviderType.Metronome,
        Q = "q",
        TiersMode = BillingTiersMode.Graduated,
        UsageType = BillingPriceUsageType.Licensed,
        WithMeter = true,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListBillingProductPricesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">DeleteProductPriceAsync</a>(billingId) -> WithRawResponseTask&lt;DeleteProductPriceResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.DeleteProductPriceAsync("billing_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**billingId:** `string` — billing_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">UpsertBillingProductAsync</a>(CreateBillingProductRequestBody { ... }) -> WithRawResponseTask&lt;UpsertBillingProductResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.UpsertBillingProductAsync(
    new CreateBillingProductRequestBody { ExternalId = "external_id", Price = 1.1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateBillingProductRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ListBillingProductsAsync</a>(ListBillingProductsRequest { ... }) -> WithRawResponseTask&lt;ListBillingProductsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ListBillingProductsAsync(
    new ListBillingProductsRequest
    {
        Ids = new List<string>() { "ids" },
        IsActive = true,
        Name = "name",
        PriceUsageType = BillingPriceUsageType.Licensed,
        ProviderType = BillingProviderType.Metronome,
        Q = "q",
        RecurringChargesOnly = true,
        WithOneTimeCharges = true,
        WithPricesOnly = true,
        WithZeroPrice = true,
        WithoutLinkedToPlan = true,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListBillingProductsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">CountBillingProductsAsync</a>(CountBillingProductsRequest { ... }) -> WithRawResponseTask&lt;CountBillingProductsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.CountBillingProductsAsync(
    new CountBillingProductsRequest
    {
        Ids = new List<string>() { "ids" },
        IsActive = true,
        Name = "name",
        PriceUsageType = BillingPriceUsageType.Licensed,
        ProviderType = BillingProviderType.Metronome,
        Q = "q",
        RecurringChargesOnly = true,
        WithOneTimeCharges = true,
        WithPricesOnly = true,
        WithZeroPrice = true,
        WithoutLinkedToPlan = true,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountBillingProductsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ListCompanyBillingProfilesAsync</a>(ListCompanyBillingProfilesRequest { ... }) -> WithRawResponseTask&lt;ListCompanyBillingProfilesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ListCompanyBillingProfilesAsync(
    new ListCompanyBillingProfilesRequest
    {
        CompanyId = "company_id",
        IsDefault = true,
        ProviderType = BillingProviderType.Metronome,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCompanyBillingProfilesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">UpdateCompanyBillingProfileAsync</a>(billingProfileId, UpdateCompanyBillingProfileRequestBody { ... }) -> WithRawResponseTask&lt;UpdateCompanyBillingProfileResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.UpdateCompanyBillingProfileAsync(
    "billing_profile_id",
    new UpdateCompanyBillingProfileRequestBody
    {
        CollectionMethod = BillingCollectionMethod.ChargeAutomatically,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**billingProfileId:** `string` — billing_profile_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateCompanyBillingProfileRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">GetCompanyContractAsync</a>(billingProfileId) -> WithRawResponseTask&lt;GetCompanyContractResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.GetCompanyContractAsync("billing_profile_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**billingProfileId:** `string` — billing_profile_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">DownloadContractDocumentAsync</a>(billingProfileId) -> WithRawResponseTask&lt;Stream&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.DownloadContractDocumentAsync("billing_profile_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**billingProfileId:** `string` — billing_profile_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">UploadContractDocumentAsync</a>(billingProfileId, UploadContractDocumentRequest { ... }) -> WithRawResponseTask&lt;UploadContractDocumentResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.UploadContractDocumentAsync(
    "billing_profile_id",
    new UploadContractDocumentRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**billingProfileId:** `string` — billing_profile_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UploadContractDocumentRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">DeleteContractDocumentAsync</a>(billingProfileId) -> WithRawResponseTask&lt;DeleteContractDocumentResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.DeleteContractDocumentAsync("billing_profile_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**billingProfileId:** `string` — billing_profile_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">GetBillingSettingsAsync</a>() -> WithRawResponseTask&lt;GetBillingSettingsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.GetBillingSettingsAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">UpdateBillingSettingsAsync</a>(UpdateBillingSettingsRequestBody { ... }) -> WithRawResponseTask&lt;UpdateBillingSettingsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.UpdateBillingSettingsAsync(new UpdateBillingSettingsRequestBody());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateBillingSettingsRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">UpsertBillingSubscriptionAsync</a>(CreateBillingSubscriptionRequestBody { ... }) -> WithRawResponseTask&lt;UpsertBillingSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.UpsertBillingSubscriptionAsync(
    new CreateBillingSubscriptionRequestBody
    {
        CancelAtPeriodEnd = true,
        Currency = Currency.Aed,
        CustomerExternalId = "customer_external_id",
        Discounts = new List<BillingSubscriptionDiscount>()
        {
            new BillingSubscriptionDiscount
            {
                CouponExternalId = "coupon_external_id",
                ExternalId = "external_id",
                IsActive = true,
                StartedAt = new DateTime(2024, 01, 15, 09, 30, 00, 000),
            },
        },
        ExpiredAt = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        ProductExternalIds = new List<BillingProductPricing>()
        {
            new BillingProductPricing
            {
                Currency = Currency.Aed,
                Interval = "interval",
                Price = 1000000,
                PriceExternalId = "price_external_id",
                ProductExternalId = "product_external_id",
                Quantity = 1000000,
                UsageType = BillingPriceUsageType.Licensed,
            },
        },
        SubscriptionExternalId = "subscription_external_id",
        TotalPrice = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateBillingSubscriptionRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">GetCompanyNativeSubscriptionAsync</a>(companyId) -> WithRawResponseTask&lt;GetCompanyNativeSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.GetCompanyNativeSubscriptionAsync("company_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ApplyCompanyDiscountAsync</a>(companyId, ApplyDiscountRequestBody { ... }) -> WithRawResponseTask&lt;ApplyCompanyDiscountResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ApplyCompanyDiscountAsync(
    "company_id",
    new ApplyDiscountRequestBody { DiscountId = "discount_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `ApplyDiscountRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">EndAppliedDiscountAsync</a>(companyId, appliedDiscountId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.EndAppliedDiscountAsync("company_id", "applied_discount_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>

<dl>
<dd>

**appliedDiscountId:** `string` — applied_discount_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">MoveToDefaultPlanAsync</a>(companyId) -> WithRawResponseTask&lt;MoveToDefaultPlanResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.MoveToDefaultPlanAsync("company_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">MoveStripeToDefaultPlanAsync</a>(companyId) -> WithRawResponseTask&lt;MoveStripeToDefaultPlanResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.MoveStripeToDefaultPlanAsync("company_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">GetCompanyTrialAsync</a>(companyId) -> WithRawResponseTask&lt;GetCompanyTrialResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.GetCompanyTrialAsync("company_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">StartCompanyTrialAsync</a>(companyId, StartCompanyTrialRequestBody { ... }) -> WithRawResponseTask&lt;StartCompanyTrialResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.StartCompanyTrialAsync(
    "company_id",
    new StartCompanyTrialRequestBody
    {
        Cadence = BillingProductPriceInterval.Day,
        PlanId = "plan_id",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `StartCompanyTrialRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">UpdateCompanyTrialAsync</a>(companyId, UpdateCompanyTrialRequestBody { ... }) -> WithRawResponseTask&lt;UpdateCompanyTrialResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.UpdateCompanyTrialAsync("company_id", new UpdateCompanyTrialRequestBody());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateCompanyTrialRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ConvertCompanyTrialAsync</a>(companyId) -> WithRawResponseTask&lt;ConvertCompanyTrialResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ConvertCompanyTrialAsync("company_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">EndCompanyTrialAsync</a>(companyId) -> WithRawResponseTask&lt;EndCompanyTrialResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.EndCompanyTrialAsync("company_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">GetCompanyUpcomingInvoicesAsync</a>(companyId) -> WithRawResponseTask&lt;GetCompanyUpcomingInvoicesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.GetCompanyUpcomingInvoicesAsync("company_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ListBillingInvoicesAsync</a>(ListBillingInvoicesRequest { ... }) -> WithRawResponseTask&lt;ListBillingInvoicesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ListBillingInvoicesAsync(
    new ListBillingInvoicesRequest
    {
        CompanyId = "company_id",
        ContractId = "contract_id",
        DocumentState = InvoiceDocumentState.Credited,
        PastDue = true,
        ProviderType = BillingProviderType.Metronome,
        Q = "q",
        Status = InvoiceStatus.Draft,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListBillingInvoicesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">GetBillingInvoiceAsync</a>(invoiceId) -> WithRawResponseTask&lt;GetBillingInvoiceResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.GetBillingInvoiceAsync("invoice_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**invoiceId:** `string` — invoice_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ChargeNativeInvoiceAsync</a>(invoiceId) -> WithRawResponseTask&lt;ChargeNativeInvoiceResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ChargeNativeInvoiceAsync("invoice_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**invoiceId:** `string` — invoice_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ExportNativeInvoiceAsync</a>(invoiceId) -> WithRawResponseTask&lt;Stream&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ExportNativeInvoiceAsync("invoice_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**invoiceId:** `string` — invoice_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">FinalizeNativeInvoiceAsync</a>(invoiceId) -> WithRawResponseTask&lt;FinalizeNativeInvoiceResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.FinalizeNativeInvoiceAsync("invoice_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**invoiceId:** `string` — invoice_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">ReissueNativeInvoiceLinkAsync</a>(invoiceId) -> WithRawResponseTask&lt;ReissueNativeInvoiceLinkResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.ReissueNativeInvoiceLinkAsync("invoice_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**invoiceId:** `string` — invoice_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">RevokeNativeInvoiceLinkAsync</a>(invoiceId) -> WithRawResponseTask&lt;RevokeNativeInvoiceLinkResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.RevokeNativeInvoiceLinkAsync("invoice_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**invoiceId:** `string` — invoice_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">MarkBillingInvoicePaidAsync</a>(invoiceId, MarkInvoicePaidRequestBody { ... }) -> WithRawResponseTask&lt;MarkBillingInvoicePaidResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.MarkBillingInvoicePaidAsync(
    "invoice_id",
    new MarkInvoicePaidRequestBody { IdempotencyKey = "idempotency_key" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**invoiceId:** `string` — invoice_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `MarkInvoicePaidRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">UpdateInvoicePaymentOptionsAsync</a>(invoiceId, UpdateInvoicePaymentOptionsRequestBody { ... }) -> WithRawResponseTask&lt;UpdateInvoicePaymentOptionsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.UpdateInvoicePaymentOptionsAsync(
    "invoice_id",
    new UpdateInvoicePaymentOptionsRequestBody { Collector = Collector.External }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**invoiceId:** `string` — invoice_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateInvoicePaymentOptionsRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">DownloadNativeInvoicePdfAsync</a>(invoiceId) -> WithRawResponseTask&lt;Stream&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.DownloadNativeInvoicePdfAsync("invoice_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**invoiceId:** `string` — invoice_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">VoidNativeInvoiceAsync</a>(invoiceId) -> WithRawResponseTask&lt;VoidNativeInvoiceResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.VoidNativeInvoiceAsync("invoice_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**invoiceId:** `string` — invoice_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">VoidAndReissueInvoiceAsync</a>(invoiceId, VoidAndReissueInvoiceRequestBody { ... }) -> WithRawResponseTask&lt;VoidAndReissueInvoiceResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.VoidAndReissueInvoiceAsync(
    "invoice_id",
    new VoidAndReissueInvoiceRequestBody()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**invoiceId:** `string` — invoice_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `VoidAndReissueInvoiceRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Billing.<a href="/src/SchematicHQ.Client/Billing/BillingClient.cs">CountBillingInvoicesAsync</a>(CountBillingInvoicesRequest { ... }) -> WithRawResponseTask&lt;CountBillingInvoicesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Billing.CountBillingInvoicesAsync(
    new CountBillingInvoicesRequest
    {
        CompanyId = "company_id",
        ContractId = "contract_id",
        DocumentState = InvoiceDocumentState.Credited,
        PastDue = true,
        ProviderType = BillingProviderType.Metronome,
        Q = "q",
        Status = InvoiceStatus.Draft,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountBillingInvoicesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## credits
<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">ListBillingCreditsAsync</a>(ListBillingCreditsRequest { ... }) -> WithRawResponseTask&lt;ListBillingCreditsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.ListBillingCreditsAsync(
    new ListBillingCreditsRequest
    {
        Ids = new List<string>() { "ids" },
        Name = "name",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListBillingCreditsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">CreateBillingCreditAsync</a>(CreateBillingCreditRequestBody { ... }) -> WithRawResponseTask&lt;CreateBillingCreditResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.CreateBillingCreditAsync(
    new CreateBillingCreditRequestBody
    {
        Currency = Currency.Aed,
        Description = "description",
        Name = "name",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateBillingCreditRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">GetSingleBillingCreditAsync</a>(creditId) -> WithRawResponseTask&lt;GetSingleBillingCreditResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.GetSingleBillingCreditAsync("credit_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**creditId:** `string` — credit_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">UpdateBillingCreditAsync</a>(creditId, UpdateBillingCreditRequestBody { ... }) -> WithRawResponseTask&lt;UpdateBillingCreditResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.UpdateBillingCreditAsync(
    "credit_id",
    new UpdateBillingCreditRequestBody { Description = "description", Name = "name" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**creditId:** `string` — credit_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateBillingCreditRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">SoftDeleteBillingCreditAsync</a>(creditId) -> WithRawResponseTask&lt;SoftDeleteBillingCreditResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.SoftDeleteBillingCreditAsync("credit_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**creditId:** `string` — credit_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">ListCompanyCreditBalancesAsync</a>(ListCompanyCreditBalancesRequest { ... }) -> WithRawResponseTask&lt;ListCompanyCreditBalancesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.ListCompanyCreditBalancesAsync(
    new ListCompanyCreditBalancesRequest { CompanyId = "company_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCompanyCreditBalancesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">GetCreditBalanceTimeSeriesAsync</a>(GetCreditBalanceTimeSeriesRequest { ... }) -> WithRawResponseTask&lt;GetCreditBalanceTimeSeriesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.GetCreditBalanceTimeSeriesAsync(
    new GetCreditBalanceTimeSeriesRequest
    {
        BillingCreditId = "billing_credit_id",
        CompanyId = "company_id",
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetCreditBalanceTimeSeriesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">ListCreditBundlesAsync</a>(ListCreditBundlesRequest { ... }) -> WithRawResponseTask&lt;ListCreditBundlesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.ListCreditBundlesAsync(
    new ListCreditBundlesRequest
    {
        Ids = new List<string>() { "ids" },
        CreditId = "credit_id",
        Status = BillingCreditBundleStatus.Active,
        BundleType = "fixed",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCreditBundlesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">CreateCreditBundleAsync</a>(CreateCreditBundleRequestBody { ... }) -> WithRawResponseTask&lt;CreateCreditBundleResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.CreateCreditBundleAsync(
    new CreateCreditBundleRequestBody
    {
        BundleName = "bundle_name",
        CreditId = "credit_id",
        Currency = Currency.Aed,
        PricePerUnit = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateCreditBundleRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">GetCreditBundleAsync</a>(bundleId) -> WithRawResponseTask&lt;GetCreditBundleResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.GetCreditBundleAsync("bundle_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**bundleId:** `string` — bundle_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">UpdateCreditBundleDetailsAsync</a>(bundleId, UpdateCreditBundleDetailsRequestBody { ... }) -> WithRawResponseTask&lt;UpdateCreditBundleDetailsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.UpdateCreditBundleDetailsAsync(
    "bundle_id",
    new UpdateCreditBundleDetailsRequestBody { BundleName = "bundle_name", PricePerUnit = 1000000 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**bundleId:** `string` — bundle_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateCreditBundleDetailsRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">DeleteCreditBundleAsync</a>(bundleId) -> WithRawResponseTask&lt;DeleteCreditBundleResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.DeleteCreditBundleAsync("bundle_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**bundleId:** `string` — bundle_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">CountCreditBundlesAsync</a>(CountCreditBundlesRequest { ... }) -> WithRawResponseTask&lt;CountCreditBundlesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.CountCreditBundlesAsync(
    new CountCreditBundlesRequest
    {
        Ids = new List<string>() { "ids" },
        CreditId = "credit_id",
        Status = BillingCreditBundleStatus.Active,
        BundleType = "fixed",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountCreditBundlesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">ListCompanyCreditOverdraftsAsync</a>(ListCompanyCreditOverdraftsRequest { ... }) -> WithRawResponseTask&lt;ListCompanyCreditOverdraftsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.ListCompanyCreditOverdraftsAsync(
    new ListCompanyCreditOverdraftsRequest { CompanyId = "company_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCompanyCreditOverdraftsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">SaveCompanyCreditOverdraftAsync</a>(SaveCompanyCreditOverdraftRequestBody { ... }) -> WithRawResponseTask&lt;SaveCompanyCreditOverdraftResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.SaveCompanyCreditOverdraftAsync(
    new SaveCompanyCreditOverdraftRequestBody { CompanyId = "company_id", CreditId = "credit_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SaveCompanyCreditOverdraftRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">DeleteCompanyCreditOverdraftAsync</a>(companyId, creditId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.DeleteCompanyCreditOverdraftAsync("company_id", "credit_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>

<dl>
<dd>

**creditId:** `string` — credit_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">CountBillingCreditsAsync</a>(CountBillingCreditsRequest { ... }) -> WithRawResponseTask&lt;CountBillingCreditsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.CountBillingCreditsAsync(
    new CountBillingCreditsRequest
    {
        Ids = new List<string>() { "ids" },
        Name = "name",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountBillingCreditsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">DeductCompanyCreditsAsync</a>(DeductCompanyCreditsRequestBody { ... }) -> WithRawResponseTask&lt;DeductCompanyCreditsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.DeductCompanyCreditsAsync(
    new DeductCompanyCreditsRequestBody
    {
        CompanyId = "company_id",
        CreditId = "credit_id",
        Quantity = 1.1,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `DeductCompanyCreditsRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">ZeroOutGrantAsync</a>(grantId, ZeroOutGrantRequestBody { ... }) -> WithRawResponseTask&lt;ZeroOutGrantResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.ZeroOutGrantAsync("grant_id", new ZeroOutGrantRequestBody());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**grantId:** `string` — grant_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `ZeroOutGrantRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">GrantBillingCreditsToCompanyAsync</a>(CreateCompanyCreditGrant { ... }) -> WithRawResponseTask&lt;GrantBillingCreditsToCompanyResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.GrantBillingCreditsToCompanyAsync(
    new CreateCompanyCreditGrant
    {
        CompanyId = "company_id",
        CreditId = "credit_id",
        Quantity = 1000000,
        Reason = BillingCreditGrantReason.Adjustment,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateCompanyCreditGrant` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">CountCompanyGrantsAsync</a>(CountCompanyGrantsRequest { ... }) -> WithRawResponseTask&lt;CountCompanyGrantsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.CountCompanyGrantsAsync(
    new CountCompanyGrantsRequest
    {
        CompanyId = "company_id",
        Order = CreditGrantSortOrder.CreatedAt,
        Dir = SortDirection.Asc,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountCompanyGrantsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">ListCompanyGrantsAsync</a>(ListCompanyGrantsRequest { ... }) -> WithRawResponseTask&lt;ListCompanyGrantsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.ListCompanyGrantsAsync(
    new ListCompanyGrantsRequest
    {
        CompanyId = "company_id",
        Order = CreditGrantSortOrder.CreatedAt,
        Dir = SortDirection.Asc,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCompanyGrantsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">CountBillingCreditsGrantsAsync</a>(CountBillingCreditsGrantsRequest { ... }) -> WithRawResponseTask&lt;CountBillingCreditsGrantsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.CountBillingCreditsGrantsAsync(
    new CountBillingCreditsGrantsRequest
    {
        CreditId = "credit_id",
        Ids = new List<string>() { "ids" },
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountBillingCreditsGrantsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">ListGrantsForCreditAsync</a>(ListGrantsForCreditRequest { ... }) -> WithRawResponseTask&lt;ListGrantsForCreditResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.ListGrantsForCreditAsync(
    new ListGrantsForCreditRequest
    {
        CreditId = "credit_id",
        Ids = new List<string>() { "ids" },
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListGrantsForCreditRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">AcquireCreditLeaseAsync</a>(AcquireCreditLeaseRequestBody { ... }) -> WithRawResponseTask&lt;AcquireCreditLeaseResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.AcquireCreditLeaseAsync(
    new AcquireCreditLeaseRequestBody
    {
        CompanyId = "company_id",
        CreditTypeId = "credit_type_id",
        RequestedAmount = 1.1,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `AcquireCreditLeaseRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">ExtendCreditLeaseAsync</a>(leaseId, ExtendCreditLeaseRequestBody { ... }) -> WithRawResponseTask&lt;ExtendCreditLeaseResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.ExtendCreditLeaseAsync(
    "lease_id",
    new ExtendCreditLeaseRequestBody { AdditionalAmount = 1.1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**leaseId:** `string` — lease_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `ExtendCreditLeaseRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">ReleaseCreditLeaseAsync</a>(leaseId) -> WithRawResponseTask&lt;ReleaseCreditLeaseResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.ReleaseCreditLeaseAsync("lease_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**leaseId:** `string` — lease_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">ListBillingPlanCreditGrantsAsync</a>(ListBillingPlanCreditGrantsRequest { ... }) -> WithRawResponseTask&lt;ListBillingPlanCreditGrantsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.ListBillingPlanCreditGrantsAsync(
    new ListBillingPlanCreditGrantsRequest
    {
        CreditId = "credit_id",
        Ids = new List<string>() { "ids" },
        PlanId = "plan_id",
        PlanIds = new List<string>() { "plan_ids" },
        PlanVersionId = "plan_version_id",
        PlanVersionIds = new List<string>() { "plan_version_ids" },
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListBillingPlanCreditGrantsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">CreateBillingPlanCreditGrantAsync</a>(CreateBillingPlanCreditGrantRequestBody { ... }) -> WithRawResponseTask&lt;CreateBillingPlanCreditGrantResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.CreateBillingPlanCreditGrantAsync(
    new CreateBillingPlanCreditGrantRequestBody
    {
        CreditAmount = 1000000,
        CreditId = "credit_id",
        PlanId = "plan_id",
        ResetCadence = BillingPlanCreditGrantResetCadence.Daily,
        ResetStart = BillingPlanCreditGrantResetStart.BillingPeriod,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateBillingPlanCreditGrantRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">GetSingleBillingPlanCreditGrantAsync</a>(planGrantId) -> WithRawResponseTask&lt;GetSingleBillingPlanCreditGrantResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.GetSingleBillingPlanCreditGrantAsync("plan_grant_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planGrantId:** `string` — plan_grant_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">UpdateBillingPlanCreditGrantAsync</a>(planGrantId, UpdateBillingPlanCreditGrantRequestBody { ... }) -> WithRawResponseTask&lt;UpdateBillingPlanCreditGrantResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.UpdateBillingPlanCreditGrantAsync(
    "plan_grant_id",
    new UpdateBillingPlanCreditGrantRequestBody
    {
        ResetCadence = BillingPlanCreditGrantResetCadence.Daily,
        ResetStart = BillingPlanCreditGrantResetStart.BillingPeriod,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planGrantId:** `string` — plan_grant_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateBillingPlanCreditGrantRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">DeleteBillingPlanCreditGrantAsync</a>(planGrantId, DeleteBillingPlanCreditGrantRequest { ... }) -> WithRawResponseTask&lt;DeleteBillingPlanCreditGrantResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.DeleteBillingPlanCreditGrantAsync(
    "plan_grant_id",
    new DeleteBillingPlanCreditGrantRequest { ApplyToExisting = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planGrantId:** `string` — plan_grant_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteBillingPlanCreditGrantRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">CountBillingPlanCreditGrantsAsync</a>(CountBillingPlanCreditGrantsRequest { ... }) -> WithRawResponseTask&lt;CountBillingPlanCreditGrantsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.CountBillingPlanCreditGrantsAsync(
    new CountBillingPlanCreditGrantsRequest
    {
        CreditId = "credit_id",
        Ids = new List<string>() { "ids" },
        PlanId = "plan_id",
        PlanIds = new List<string>() { "plan_ids" },
        PlanVersionId = "plan_version_id",
        PlanVersionIds = new List<string>() { "plan_version_ids" },
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountBillingPlanCreditGrantsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">ReserveCreditsAsync</a>(ReserveCreditsRequestBody { ... }) -> WithRawResponseTask&lt;ReserveCreditsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.ReserveCreditsAsync(
    new ReserveCreditsRequestBody
    {
        Amount = 1.1,
        CompanyId = "company_id",
        CreditTypeId = "credit_type_id",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ReserveCreditsRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">ReleaseCreditReservationAsync</a>(reservationId) -> WithRawResponseTask&lt;ReleaseCreditReservationResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.ReleaseCreditReservationAsync("reservation_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**reservationId:** `string` — reservation_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">ListCreditSpendPoliciesAsync</a>(ListCreditSpendPoliciesRequest { ... }) -> WithRawResponseTask&lt;ListCreditSpendPoliciesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.ListCreditSpendPoliciesAsync(
    new ListCreditSpendPoliciesRequest
    {
        BillingCreditId = "billing_credit_id",
        CompanyId = "company_id",
        ScopeType = CreditSpendPolicyScope.Company,
        UserId = "user_id",
        UserIds = new List<string>() { "user_ids" },
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCreditSpendPoliciesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">CreateCreditSpendPolicyAsync</a>(CreateCreditSpendPolicyRequestBody { ... }) -> WithRawResponseTask&lt;CreateCreditSpendPolicyResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.CreateCreditSpendPolicyAsync(
    new CreateCreditSpendPolicyRequestBody { BillingCreditId = "billing_credit_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateCreditSpendPolicyRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">GetCreditSpendPolicyAsync</a>(spendPolicyId) -> WithRawResponseTask&lt;GetCreditSpendPolicyResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.GetCreditSpendPolicyAsync("spend_policy_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**spendPolicyId:** `string` — spend_policy_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">UpdateCreditSpendPolicyAsync</a>(spendPolicyId, UpdateCreditSpendPolicyRequestBody { ... }) -> WithRawResponseTask&lt;UpdateCreditSpendPolicyResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.UpdateCreditSpendPolicyAsync(
    "spend_policy_id",
    new UpdateCreditSpendPolicyRequestBody()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**spendPolicyId:** `string` — spend_policy_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateCreditSpendPolicyRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">DeleteCreditSpendPolicyAsync</a>(spendPolicyId) -> WithRawResponseTask&lt;DeleteCreditSpendPolicyResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.DeleteCreditSpendPolicyAsync("spend_policy_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**spendPolicyId:** `string` — spend_policy_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">CountCreditSpendPoliciesAsync</a>(CountCreditSpendPoliciesRequest { ... }) -> WithRawResponseTask&lt;CountCreditSpendPoliciesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.CountCreditSpendPoliciesAsync(
    new CountCreditSpendPoliciesRequest
    {
        BillingCreditId = "billing_credit_id",
        CompanyId = "company_id",
        ScopeType = CreditSpendPolicyScope.Company,
        UserId = "user_id",
        UserIds = new List<string>() { "user_ids" },
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountCreditSpendPoliciesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">GetCreditSpendPolicyUsageAsync</a>(GetCreditSpendPolicyUsageRequest { ... }) -> WithRawResponseTask&lt;GetCreditSpendPolicyUsageResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.GetCreditSpendPolicyUsageAsync(
    new GetCreditSpendPolicyUsageRequest
    {
        BillingCreditId = "billing_credit_id",
        CompanyId = "company_id",
        UserIds = new List<string>() { "user_ids" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetCreditSpendPolicyUsageRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">ListCreditEventLedgerAsync</a>(ListCreditEventLedgerRequest { ... }) -> WithRawResponseTask&lt;ListCreditEventLedgerResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.ListCreditEventLedgerAsync(
    new ListCreditEventLedgerRequest
    {
        BillingCreditId = "billing_credit_id",
        CompanyId = "company_id",
        EndTime = "end_time",
        EventType = CreditEventType.Adjustment,
        FeatureId = "feature_id",
        SourceEventId = "source_event_id",
        StartTime = "start_time",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCreditEventLedgerRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">GetCreditEventLedgerEntryAsync</a>(ledgerEntryId) -> WithRawResponseTask&lt;GetCreditEventLedgerEntryResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.GetCreditEventLedgerEntryAsync("ledger_entry_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**ledgerEntryId:** `string` — ledger_entry_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Credits.<a href="/src/SchematicHQ.Client/Credits/CreditsClient.cs">CountCreditEventLedgerAsync</a>(CountCreditEventLedgerRequest { ... }) -> WithRawResponseTask&lt;CountCreditEventLedgerResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Credits.CountCreditEventLedgerAsync(
    new CountCreditEventLedgerRequest
    {
        BillingCreditId = "billing_credit_id",
        CompanyId = "company_id",
        EndTime = "end_time",
        EventType = CreditEventType.Adjustment,
        FeatureId = "feature_id",
        SourceEventId = "source_event_id",
        StartTime = "start_time",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountCreditEventLedgerRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## catalogs
<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">ListCatalogsAsync</a>(ListCatalogsRequest { ... }) -> WithRawResponseTask&lt;ListCatalogsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.ListCatalogsAsync(
    new ListCatalogsRequest
    {
        IsDefault = true,
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCatalogsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">CreateCatalogAsync</a>(CreateCatalogRequestBody { ... }) -> WithRawResponseTask&lt;CreateCatalogResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.CreateCatalogAsync(new CreateCatalogRequestBody { Name = "name" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateCatalogRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">GetCatalogAsync</a>(catalogId) -> WithRawResponseTask&lt;GetCatalogResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.GetCatalogAsync("catalog_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**catalogId:** `string` — catalog_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">UpdateCatalogAsync</a>(catalogId, UpdateCatalogRequestBody { ... }) -> WithRawResponseTask&lt;UpdateCatalogResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.UpdateCatalogAsync("catalog_id", new UpdateCatalogRequestBody());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**catalogId:** `string` — catalog_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateCatalogRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">DeleteCatalogAsync</a>(catalogId) -> WithRawResponseTask&lt;DeleteCatalogResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.DeleteCatalogAsync("catalog_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**catalogId:** `string` — catalog_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">GetConfigurationAsync</a>(catalogId) -> WithRawResponseTask&lt;GetConfigurationResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.GetConfigurationAsync("catalog_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**catalogId:** `string` — catalog_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">UpdateConfigurationAsync</a>(catalogId, UpdateCatalogConfigurationRequestBody { ... }) -> WithRawResponseTask&lt;UpdateConfigurationResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.UpdateConfigurationAsync(
    "catalog_id",
    new UpdateCatalogConfigurationRequestBody()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**catalogId:** `string` — catalog_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateCatalogConfigurationRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">GetCreditBundlesInCatalogAsync</a>(catalogId) -> WithRawResponseTask&lt;GetCreditBundlesInCatalogResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.GetCreditBundlesInCatalogAsync("catalog_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**catalogId:** `string` — catalog_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">AddCreditBundleAsync</a>(catalogId, creditBundleId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.AddCreditBundleAsync("catalog_id", "credit_bundle_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**catalogId:** `string` — catalog_id
    
</dd>
</dl>

<dl>
<dd>

**creditBundleId:** `string` — credit_bundle_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">RemoveCreditBundleAsync</a>(catalogId, creditBundleId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.RemoveCreditBundleAsync("catalog_id", "credit_bundle_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**catalogId:** `string` — catalog_id
    
</dd>
</dl>

<dl>
<dd>

**creditBundleId:** `string` — credit_bundle_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">GetDerivedFeaturesAsync</a>(catalogId) -> WithRawResponseTask&lt;GetDerivedFeaturesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.GetDerivedFeaturesAsync("catalog_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**catalogId:** `string` — catalog_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">GetPlansInCatalogAsync</a>(catalogId) -> WithRawResponseTask&lt;GetPlansInCatalogResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.GetPlansInCatalogAsync("catalog_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**catalogId:** `string` — catalog_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">AddPlanAsync</a>(catalogId, planId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.AddPlanAsync("catalog_id", "plan_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**catalogId:** `string` — catalog_id
    
</dd>
</dl>

<dl>
<dd>

**planId:** `string` — plan_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">RemovePlanAsync</a>(catalogId, planId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.RemovePlanAsync("catalog_id", "plan_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**catalogId:** `string` — catalog_id
    
</dd>
</dl>

<dl>
<dd>

**planId:** `string` — plan_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">GetPublicCatalogAsync</a>() -> WithRawResponseTask&lt;GetPublicCatalogResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.GetPublicCatalogAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Catalogs.<a href="/src/SchematicHQ.Client/Catalogs/CatalogsClient.cs">GetPublicCatalogByIdAsync</a>(catalogId) -> WithRawResponseTask&lt;GetPublicCatalogByIdResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Catalogs.GetPublicCatalogByIdAsync("catalog_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**catalogId:** `string` — catalog_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## checkout
<details><summary><code>client.Checkout.<a href="/src/SchematicHQ.Client/Checkout/CheckoutClient.cs">InternalAsync</a>(ChangeSubscriptionInternalRequestBody { ... }) -> WithRawResponseTask&lt;CheckoutInternalResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Checkout.InternalAsync(
    new ChangeSubscriptionInternalRequestBody
    {
        AddOnIds = new List<UpdateAddOnRequestBody>()
        {
            new UpdateAddOnRequestBody { AddOnId = "add_on_id", PriceId = "price_id" },
        },
        AutoTopupOverrides = new List<UpdateAutoTopupOverrideRequestBody>()
        {
            new UpdateAutoTopupOverrideRequestBody { PlanCreditGrantId = "plan_credit_grant_id" },
        },
        CompanyId = "company_id",
        CreditBundles = new List<UpdateCreditBundleRequestBody>()
        {
            new UpdateCreditBundleRequestBody { BundleId = "bundle_id", Quantity = 1000000 },
        },
        CustomCreditAmounts = new List<UpdateCustomCreditAmountRequestBody>()
        {
            new UpdateCustomCreditAmountRequestBody
            {
                CatalogId = "catalog_id",
                CreditId = "credit_id",
                Quantity = 1000000,
            },
        },
        CustomFieldValues = new List<CheckoutFieldValue>()
        {
            new CheckoutFieldValue { Id = "id", Value = "value" },
        },
        NewPlanId = "new_plan_id",
        NewPriceId = "new_price_id",
        PayInAdvance = new List<UpdatePayInAdvanceRequestBody>()
        {
            new UpdatePayInAdvanceRequestBody { PriceId = "price_id", Quantity = 1000000 },
        },
        SkipTrial = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ChangeSubscriptionInternalRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Checkout.<a href="/src/SchematicHQ.Client/Checkout/CheckoutClient.cs">GetCheckoutDataAsync</a>(CheckoutDataRequestBody { ... }) -> WithRawResponseTask&lt;GetCheckoutDataResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Checkout.GetCheckoutDataAsync(
    new CheckoutDataRequestBody { CompanyId = "company_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CheckoutDataRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Checkout.<a href="/src/SchematicHQ.Client/Checkout/CheckoutClient.cs">PreviewCheckoutInternalAsync</a>(ChangeSubscriptionInternalRequestBody { ... }) -> WithRawResponseTask&lt;PreviewCheckoutInternalResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Checkout.PreviewCheckoutInternalAsync(
    new ChangeSubscriptionInternalRequestBody
    {
        AddOnIds = new List<UpdateAddOnRequestBody>()
        {
            new UpdateAddOnRequestBody { AddOnId = "add_on_id", PriceId = "price_id" },
        },
        AutoTopupOverrides = new List<UpdateAutoTopupOverrideRequestBody>()
        {
            new UpdateAutoTopupOverrideRequestBody { PlanCreditGrantId = "plan_credit_grant_id" },
        },
        CompanyId = "company_id",
        CreditBundles = new List<UpdateCreditBundleRequestBody>()
        {
            new UpdateCreditBundleRequestBody { BundleId = "bundle_id", Quantity = 1000000 },
        },
        CustomCreditAmounts = new List<UpdateCustomCreditAmountRequestBody>()
        {
            new UpdateCustomCreditAmountRequestBody
            {
                CatalogId = "catalog_id",
                CreditId = "credit_id",
                Quantity = 1000000,
            },
        },
        CustomFieldValues = new List<CheckoutFieldValue>()
        {
            new CheckoutFieldValue { Id = "id", Value = "value" },
        },
        NewPlanId = "new_plan_id",
        NewPriceId = "new_price_id",
        PayInAdvance = new List<UpdatePayInAdvanceRequestBody>()
        {
            new UpdatePayInAdvanceRequestBody { PriceId = "price_id", Quantity = 1000000 },
        },
        SkipTrial = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ChangeSubscriptionInternalRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Checkout.<a href="/src/SchematicHQ.Client/Checkout/CheckoutClient.cs">GetCompanyBillingDetailsAsync</a>(companyId) -> WithRawResponseTask&lt;GetCompanyBillingDetailsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Checkout.GetCompanyBillingDetailsAsync("company_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Checkout.<a href="/src/SchematicHQ.Client/Checkout/CheckoutClient.cs">UpdateCompanyBillingDetailsAsync</a>(companyId, UpdateCompanyBillingDetailsRequestBody { ... }) -> WithRawResponseTask&lt;UpdateCompanyBillingDetailsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Checkout.UpdateCompanyBillingDetailsAsync(
    "company_id",
    new UpdateCompanyBillingDetailsRequestBody
    {
        Values = new List<CheckoutFieldValue>()
        {
            new CheckoutFieldValue { Id = "id", Value = "value" },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateCompanyBillingDetailsRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Checkout.<a href="/src/SchematicHQ.Client/Checkout/CheckoutClient.cs">ManagePlanAsync</a>(ManagePlanRequest { ... }) -> WithRawResponseTask&lt;ManagePlanResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Checkout.ManagePlanAsync(
    new ManagePlanRequest
    {
        AddOnSelections = new List<PlanSelection>() { new PlanSelection { PlanId = "plan_id" } },
        CompanyId = "company_id",
        CreditBundles = new List<UpdateCreditBundleRequestBody>()
        {
            new UpdateCreditBundleRequestBody { BundleId = "bundle_id", Quantity = 1000000 },
        },
        CustomFieldValues = new List<CheckoutFieldValue>()
        {
            new CheckoutFieldValue { Id = "id", Value = "value" },
        },
        PayInAdvanceEntitlements = new List<UpdatePayInAdvanceRequestBody>()
        {
            new UpdatePayInAdvanceRequestBody { PriceId = "price_id", Quantity = 1000000 },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ManagePlanRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Checkout.<a href="/src/SchematicHQ.Client/Checkout/CheckoutClient.cs">PreviewManagePlanAsync</a>(ManagePlanRequest { ... }) -> WithRawResponseTask&lt;PreviewManagePlanResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Checkout.PreviewManagePlanAsync(
    new ManagePlanRequest
    {
        AddOnSelections = new List<PlanSelection>() { new PlanSelection { PlanId = "plan_id" } },
        CompanyId = "company_id",
        CreditBundles = new List<UpdateCreditBundleRequestBody>()
        {
            new UpdateCreditBundleRequestBody { BundleId = "bundle_id", Quantity = 1000000 },
        },
        CustomFieldValues = new List<CheckoutFieldValue>()
        {
            new CheckoutFieldValue { Id = "id", Value = "value" },
        },
        PayInAdvanceEntitlements = new List<UpdatePayInAdvanceRequestBody>()
        {
            new UpdatePayInAdvanceRequestBody { PriceId = "price_id", Quantity = 1000000 },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ManagePlanRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Checkout.<a href="/src/SchematicHQ.Client/Checkout/CheckoutClient.cs">CancelSubscriptionAsync</a>(CancelSubscriptionRequest { ... }) -> WithRawResponseTask&lt;CancelSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Checkout.CancelSubscriptionAsync(
    new CancelSubscriptionRequest { CompanyId = "company_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CancelSubscriptionRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Checkout.<a href="/src/SchematicHQ.Client/Checkout/CheckoutClient.cs">PauseSubscriptionAsync</a>(PauseSubscriptionRequest { ... }) -> WithRawResponseTask&lt;PauseSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Checkout.PauseSubscriptionAsync(
    new PauseSubscriptionRequest { CompanyId = "company_id", Months = 1000000 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PauseSubscriptionRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Checkout.<a href="/src/SchematicHQ.Client/Checkout/CheckoutClient.cs">ResumeSubscriptionAsync</a>(ResumeSubscriptionRequest { ... }) -> WithRawResponseTask&lt;ResumeSubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Checkout.ResumeSubscriptionAsync(
    new ResumeSubscriptionRequest { CompanyId = "company_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ResumeSubscriptionRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Checkout.<a href="/src/SchematicHQ.Client/Checkout/CheckoutClient.cs">UpdateCustomerSubscriptionTrialEndAsync</a>(subscriptionId, UpdateTrialEndRequestBody { ... }) -> WithRawResponseTask&lt;UpdateCustomerSubscriptionTrialEndResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Checkout.UpdateCustomerSubscriptionTrialEndAsync(
    "subscription_id",
    new UpdateTrialEndRequestBody()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**subscriptionId:** `string` — subscription_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateTrialEndRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## companies
<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">ListCompaniesAsync</a>(ListCompaniesRequest { ... }) -> WithRawResponseTask&lt;ListCompaniesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.ListCompaniesAsync(
    new ListCompaniesRequest
    {
        CancelAtPeriodEnd = true,
        CompanyType = "company_type",
        CreditTypeIds = new List<string>() { "credit_type_ids" },
        ExcludeChildren = true,
        HasScheduledDowngrade = true,
        Ids = new List<string>() { "ids" },
        MonetizedSubscriptions = true,
        ParentId = "parent_id",
        PlanId = "plan_id",
        PlanIds = new List<string>() { "plan_ids" },
        PlanVersionId = "plan_version_id",
        PlanVersionIds = new List<string>() { "plan_version_ids" },
        PlanVersionUnpublished = true,
        Q = "q",
        SortOrderColumn = "sort_order_column",
        SortOrderDirection = SortDirection.Asc,
        SubscriptionStatuses = new List<SubscriptionStatus>() { SubscriptionStatus.Active },
        SubscriptionTypes = new List<SubscriptionType>() { SubscriptionType.Free },
        WithEntitlementFor = "with_entitlement_for",
        WithoutFeatureOverrideFor = "without_feature_override_for",
        WithoutPlan = true,
        WithoutSubscription = true,
        WithSubscription = true,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCompaniesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">UpsertCompanyAsync</a>(UpsertCompanyRequestBody { ... }) -> WithRawResponseTask&lt;UpsertCompanyResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.UpsertCompanyAsync(
    new UpsertCompanyRequestBody { Keys = new Dictionary<string, string>() { { "key", "value" } } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpsertCompanyRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">GetCompanyAsync</a>(companyId) -> WithRawResponseTask&lt;GetCompanyResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.GetCompanyAsync("company_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">DeleteCompanyAsync</a>(companyId, DeleteCompanyRequest { ... }) -> WithRawResponseTask&lt;DeleteCompanyResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.DeleteCompanyAsync(
    "company_id",
    new DeleteCompanyRequest { CancelSubscription = true, Prorate = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteCompanyRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">GetCompanyInferenceCostAsync</a>(companyId, GetCompanyInferenceCostRequest { ... }) -> WithRawResponseTask&lt;GetCompanyInferenceCostResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.GetCompanyInferenceCostAsync(
    "company_id",
    new GetCompanyInferenceCostRequest
    {
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetCompanyInferenceCostRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">GetCompanyInferenceUsageAsync</a>(companyId, GetCompanyInferenceUsageRequest { ... }) -> WithRawResponseTask&lt;GetCompanyInferenceUsageResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.GetCompanyInferenceUsageAsync(
    "company_id",
    new GetCompanyInferenceUsageRequest
    {
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        EventSubtype = "event_subtype",
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetCompanyInferenceUsageRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">SetCompanyParentAsync</a>(companyId, SetCompanyParentRequestBody { ... }) -> WithRawResponseTask&lt;SetCompanyParentResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.SetCompanyParentAsync("company_id", new SetCompanyParentRequestBody());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `SetCompanyParentRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">ClearCompanyParentAsync</a>(companyId) -> WithRawResponseTask&lt;ClearCompanyParentResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.ClearCompanyParentAsync("company_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">CountCompaniesAsync</a>(CountCompaniesRequest { ... }) -> WithRawResponseTask&lt;CountCompaniesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.CountCompaniesAsync(
    new CountCompaniesRequest
    {
        CancelAtPeriodEnd = true,
        CompanyType = "company_type",
        CreditTypeIds = new List<string>() { "credit_type_ids" },
        ExcludeChildren = true,
        HasScheduledDowngrade = true,
        Ids = new List<string>() { "ids" },
        MonetizedSubscriptions = true,
        ParentId = "parent_id",
        PlanId = "plan_id",
        PlanIds = new List<string>() { "plan_ids" },
        PlanVersionId = "plan_version_id",
        PlanVersionIds = new List<string>() { "plan_version_ids" },
        PlanVersionUnpublished = true,
        Q = "q",
        SortOrderColumn = "sort_order_column",
        SortOrderDirection = SortDirection.Asc,
        SubscriptionStatuses = new List<SubscriptionStatus>() { SubscriptionStatus.Active },
        SubscriptionTypes = new List<SubscriptionType>() { SubscriptionType.Free },
        WithEntitlementFor = "with_entitlement_for",
        WithoutFeatureOverrideFor = "without_feature_override_for",
        WithoutPlan = true,
        WithoutSubscription = true,
        WithSubscription = true,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountCompaniesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">CreateCompanyAsync</a>(UpsertCompanyRequestBody { ... }) -> WithRawResponseTask&lt;CreateCompanyResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.CreateCompanyAsync(
    new UpsertCompanyRequestBody { Keys = new Dictionary<string, string>() { { "key", "value" } } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpsertCompanyRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">DeleteCompanyByKeysAsync</a>(KeysRequestBody { ... }) -> WithRawResponseTask&lt;DeleteCompanyByKeysResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.DeleteCompanyByKeysAsync(
    new KeysRequestBody { Keys = new Dictionary<string, string>() { { "key", "value" } } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `KeysRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">LookupCompanyAsync</a>(LookupCompanyRequest { ... }) -> WithRawResponseTask&lt;LookupCompanyResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Company lookup is determined to resolve a company from its keys, similar to how many of our other apis work. 
The following approaches will all work to resolve a company and any of them are appropriate:
1. `/companies/lookup?keys={"foo": "bar", "fizz": "buzz"}`
2. `/companies/lookup?keys[foo]=bar&keys[fizz]=buzz`
2. `/companies/lookup?foo=bar&fizz=buzz`
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.LookupCompanyAsync(
    new LookupCompanyRequest { Keys = new Dictionary<string, string>() { { "keys", "keys" } } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `LookupCompanyRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">GetCompanyBillingEntityAsync</a>(GetCompanyBillingEntityRequest { ... }) -> WithRawResponseTask&lt;GetCompanyBillingEntityResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.GetCompanyBillingEntityAsync(
    new GetCompanyBillingEntityRequest { CompanyId = "company_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetCompanyBillingEntityRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">GetBillingEntitySettingsAsync</a>(companyId) -> WithRawResponseTask&lt;GetBillingEntitySettingsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.GetBillingEntitySettingsAsync("company_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">UpdateBillingEntitySettingsAsync</a>(companyId, UpdateBillingEntitySettingsRequestBody { ... }) -> WithRawResponseTask&lt;UpdateBillingEntitySettingsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.UpdateBillingEntitySettingsAsync(
    "company_id",
    new UpdateBillingEntitySettingsRequestBody { ChildrenMayChangePlan = null }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateBillingEntitySettingsRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">GetBillingEntityChildSubscriptionsAsync</a>(GetBillingEntityChildSubscriptionsRequest { ... }) -> WithRawResponseTask&lt;GetBillingEntityChildSubscriptionsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.GetBillingEntityChildSubscriptionsAsync(
    new GetBillingEntityChildSubscriptionsRequest { CompanyId = "company_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetBillingEntityChildSubscriptionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">ListCompanyMembershipsAsync</a>(ListCompanyMembershipsRequest { ... }) -> WithRawResponseTask&lt;ListCompanyMembershipsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.ListCompanyMembershipsAsync(
    new ListCompanyMembershipsRequest
    {
        CompanyId = "company_id",
        UserId = "user_id",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCompanyMembershipsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">GetOrCreateCompanyMembershipAsync</a>(GetOrCreateCompanyMembershipRequestBody { ... }) -> WithRawResponseTask&lt;GetOrCreateCompanyMembershipResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.GetOrCreateCompanyMembershipAsync(
    new GetOrCreateCompanyMembershipRequestBody { CompanyId = "company_id", UserId = "user_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetOrCreateCompanyMembershipRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">DeleteCompanyMembershipAsync</a>(companyMembershipId) -> WithRawResponseTask&lt;DeleteCompanyMembershipResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.DeleteCompanyMembershipAsync("company_membership_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyMembershipId:** `string` — company_membership_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">GetActiveCompanySubscriptionAsync</a>(GetActiveCompanySubscriptionRequest { ... }) -> WithRawResponseTask&lt;GetActiveCompanySubscriptionResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.GetActiveCompanySubscriptionAsync(
    new GetActiveCompanySubscriptionRequest
    {
        CompanyId = "company_id",
        CompanyIds = new List<string>() { "company_ids" },
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetActiveCompanySubscriptionRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">UpsertCompanyTraitAsync</a>(UpsertTraitRequestBody { ... }) -> WithRawResponseTask&lt;UpsertCompanyTraitResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.UpsertCompanyTraitAsync(
    new UpsertTraitRequestBody
    {
        Keys = new Dictionary<string, string>() { { "key", "value" } },
        Trait = "trait",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpsertTraitRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">ListEntityKeyDefinitionsAsync</a>(ListEntityKeyDefinitionsRequest { ... }) -> WithRawResponseTask&lt;ListEntityKeyDefinitionsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.ListEntityKeyDefinitionsAsync(
    new ListEntityKeyDefinitionsRequest
    {
        EntityType = EntityType.Company,
        Ids = new List<string>() { "ids" },
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListEntityKeyDefinitionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">DeleteEntityKeyDefinitionAsync</a>(entityKeyDefinitionId) -> WithRawResponseTask&lt;DeleteEntityKeyDefinitionResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.DeleteEntityKeyDefinitionAsync("entity_key_definition_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entityKeyDefinitionId:** `string` — entity_key_definition_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">CountEntityKeyDefinitionsAsync</a>(CountEntityKeyDefinitionsRequest { ... }) -> WithRawResponseTask&lt;CountEntityKeyDefinitionsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.CountEntityKeyDefinitionsAsync(
    new CountEntityKeyDefinitionsRequest
    {
        EntityType = EntityType.Company,
        Ids = new List<string>() { "ids" },
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountEntityKeyDefinitionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">CountEntityKeysAsync</a>(CountEntityKeysRequest { ... }) -> WithRawResponseTask&lt;CountEntityKeysResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.CountEntityKeysAsync(
    new CountEntityKeysRequest
    {
        DefinitionId = "definition_id",
        EntityType = EntityType.Company,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountEntityKeysRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">ListEntityTraitDefinitionsAsync</a>(ListEntityTraitDefinitionsRequest { ... }) -> WithRawResponseTask&lt;ListEntityTraitDefinitionsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.ListEntityTraitDefinitionsAsync(
    new ListEntityTraitDefinitionsRequest
    {
        EntityType = EntityType.Company,
        Ids = new List<string>() { "ids" },
        Q = "q",
        TraitType = TraitType.Boolean,
        TraitTypes = new List<TraitType>() { TraitType.Boolean },
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListEntityTraitDefinitionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">GetOrCreateEntityTraitDefinitionAsync</a>(CreateEntityTraitDefinitionRequestBody { ... }) -> WithRawResponseTask&lt;GetOrCreateEntityTraitDefinitionResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.GetOrCreateEntityTraitDefinitionAsync(
    new CreateEntityTraitDefinitionRequestBody
    {
        EntityType = EntityType.Company,
        Hierarchy = new List<string>() { "hierarchy" },
        TraitType = TraitType.Boolean,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateEntityTraitDefinitionRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">GetEntityTraitDefinitionAsync</a>(entityTraitDefinitionId) -> WithRawResponseTask&lt;GetEntityTraitDefinitionResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.GetEntityTraitDefinitionAsync("entity_trait_definition_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entityTraitDefinitionId:** `string` — entity_trait_definition_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">UpdateEntityTraitDefinitionAsync</a>(entityTraitDefinitionId, UpdateEntityTraitDefinitionRequestBody { ... }) -> WithRawResponseTask&lt;UpdateEntityTraitDefinitionResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.UpdateEntityTraitDefinitionAsync(
    "entity_trait_definition_id",
    new UpdateEntityTraitDefinitionRequestBody { TraitType = TraitType.Boolean }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entityTraitDefinitionId:** `string` — entity_trait_definition_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateEntityTraitDefinitionRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">DeleteEntityTraitDefinitionAsync</a>(entityTraitDefinitionId) -> WithRawResponseTask&lt;DeleteEntityTraitDefinitionResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.DeleteEntityTraitDefinitionAsync("entity_trait_definition_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entityTraitDefinitionId:** `string` — entity_trait_definition_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">GetEntityTraitDefinitionUsageAsync</a>(entityTraitDefinitionId) -> WithRawResponseTask&lt;GetEntityTraitDefinitionUsageResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.GetEntityTraitDefinitionUsageAsync("entity_trait_definition_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**entityTraitDefinitionId:** `string` — entity_trait_definition_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">CountEntityTraitDefinitionsAsync</a>(CountEntityTraitDefinitionsRequest { ... }) -> WithRawResponseTask&lt;CountEntityTraitDefinitionsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.CountEntityTraitDefinitionsAsync(
    new CountEntityTraitDefinitionsRequest
    {
        EntityType = EntityType.Company,
        Ids = new List<string>() { "ids" },
        Q = "q",
        TraitType = TraitType.Boolean,
        TraitTypes = new List<TraitType>() { TraitType.Boolean },
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountEntityTraitDefinitionsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">GetEntityTraitValuesAsync</a>(GetEntityTraitValuesRequest { ... }) -> WithRawResponseTask&lt;GetEntityTraitValuesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.GetEntityTraitValuesAsync(
    new GetEntityTraitValuesRequest
    {
        DefinitionId = "definition_id",
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetEntityTraitValuesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">CountEntityTraitsAsync</a>(CountEntityTraitsRequest { ... }) -> WithRawResponseTask&lt;CountEntityTraitsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.CountEntityTraitsAsync(
    new CountEntityTraitsRequest
    {
        DefinitionId = "definition_id",
        EntityType = EntityType.Company,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountEntityTraitsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">ListPlanChangesAsync</a>(ListPlanChangesRequest { ... }) -> WithRawResponseTask&lt;ListPlanChangesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.ListPlanChangesAsync(
    new ListPlanChangesRequest
    {
        Action = PlanChangeAction.AccessReinstated,
        BasePlanAction = PlanChangeBasePlanAction.Fallback,
        CompanyId = "company_id",
        CompanyIds = new List<string>() { "company_ids" },
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListPlanChangesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">GetPlanChangeAsync</a>(planChangeId) -> WithRawResponseTask&lt;GetPlanChangeResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.GetPlanChangeAsync("plan_change_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planChangeId:** `string` — plan_change_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">ListPlanTraitsAsync</a>(ListPlanTraitsRequest { ... }) -> WithRawResponseTask&lt;ListPlanTraitsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.ListPlanTraitsAsync(
    new ListPlanTraitsRequest
    {
        Ids = new List<string>() { "ids" },
        PlanId = "plan_id",
        TraitId = "trait_id",
        TraitIds = new List<string>() { "trait_ids" },
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListPlanTraitsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">GetPlanTraitAsync</a>(planTraitId) -> WithRawResponseTask&lt;GetPlanTraitResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.GetPlanTraitAsync("plan_trait_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planTraitId:** `string` — plan_trait_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">UpdatePlanTraitsBulkAsync</a>(UpdatePlanTraitBulkRequestBody { ... }) -> WithRawResponseTask&lt;UpdatePlanTraitsBulkResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.UpdatePlanTraitsBulkAsync(
    new UpdatePlanTraitBulkRequestBody
    {
        ApplyToExistingCompanies = true,
        PlanId = "plan_id",
        Traits = new List<UpdatePlanTraitTraitRequestBody>()
        {
            new UpdatePlanTraitTraitRequestBody
            {
                TraitId = "trait_id",
                TraitValue = "trait_value",
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdatePlanTraitBulkRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">CountPlanTraitsAsync</a>(CountPlanTraitsRequest { ... }) -> WithRawResponseTask&lt;CountPlanTraitsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.CountPlanTraitsAsync(
    new CountPlanTraitsRequest
    {
        Ids = new List<string>() { "ids" },
        PlanId = "plan_id",
        TraitId = "trait_id",
        TraitIds = new List<string>() { "trait_ids" },
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountPlanTraitsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">UpsertUserTraitAsync</a>(UpsertTraitRequestBody { ... }) -> WithRawResponseTask&lt;UpsertUserTraitResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.UpsertUserTraitAsync(
    new UpsertTraitRequestBody
    {
        Keys = new Dictionary<string, string>() { { "key", "value" } },
        Trait = "trait",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpsertTraitRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">ListUsersAsync</a>(ListUsersRequest { ... }) -> WithRawResponseTask&lt;ListUsersResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.ListUsersAsync(
    new ListUsersRequest
    {
        CompanyId = "company_id",
        Ids = new List<string>() { "ids" },
        PlanId = "plan_id",
        Q = "q",
        SortOrderColumn = "sort_order_column",
        SortOrderDirection = SortDirection.Asc,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListUsersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">UpsertUserAsync</a>(UpsertUserRequestBody { ... }) -> WithRawResponseTask&lt;UpsertUserResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.UpsertUserAsync(
    new UpsertUserRequestBody { Keys = new Dictionary<string, string>() { { "key", "value" } } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpsertUserRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">GetUserAsync</a>(userId) -> WithRawResponseTask&lt;GetUserResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.GetUserAsync("user_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**userId:** `string` — user_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">DeleteUserAsync</a>(userId) -> WithRawResponseTask&lt;DeleteUserResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.DeleteUserAsync("user_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**userId:** `string` — user_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">CountUsersAsync</a>(CountUsersRequest { ... }) -> WithRawResponseTask&lt;CountUsersResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.CountUsersAsync(
    new CountUsersRequest
    {
        CompanyId = "company_id",
        Ids = new List<string>() { "ids" },
        PlanId = "plan_id",
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountUsersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">CreateUserAsync</a>(UpsertUserRequestBody { ... }) -> WithRawResponseTask&lt;CreateUserResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.CreateUserAsync(
    new UpsertUserRequestBody { Keys = new Dictionary<string, string>() { { "key", "value" } } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpsertUserRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">DeleteUserByKeysAsync</a>(KeysRequestBody { ... }) -> WithRawResponseTask&lt;DeleteUserByKeysResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.DeleteUserByKeysAsync(
    new KeysRequestBody { Keys = new Dictionary<string, string>() { { "key", "value" } } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `KeysRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Companies.<a href="/src/SchematicHQ.Client/Companies/CompaniesClient.cs">LookupUserAsync</a>(LookupUserRequest { ... }) -> WithRawResponseTask&lt;LookupUserResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Companies.LookupUserAsync(
    new LookupUserRequest { Keys = new Dictionary<string, string>() { { "keys", "keys" } } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `LookupUserRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## entitlements
<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">ListCompanyOverridesAsync</a>(ListCompanyOverridesRequest { ... }) -> WithRawResponseTask&lt;ListCompanyOverridesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.ListCompanyOverridesAsync(
    new ListCompanyOverridesRequest
    {
        CompanyId = "company_id",
        CompanyIds = new List<string>() { "company_ids" },
        FeatureId = "feature_id",
        FeatureIds = new List<string>() { "feature_ids" },
        Ids = new List<string>() { "ids" },
        WithoutExpired = true,
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCompanyOverridesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">CreateCompanyOverrideAsync</a>(CreateCompanyOverrideRequestBody { ... }) -> WithRawResponseTask&lt;CreateCompanyOverrideResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.CreateCompanyOverrideAsync(
    new CreateCompanyOverrideRequestBody
    {
        CompanyId = "company_id",
        FeatureId = "feature_id",
        ValueType = EntitlementValueType.Boolean,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateCompanyOverrideRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">GetCompanyOverrideAsync</a>(companyOverrideId) -> WithRawResponseTask&lt;GetCompanyOverrideResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.GetCompanyOverrideAsync("company_override_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyOverrideId:** `string` — company_override_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">UpdateCompanyOverrideAsync</a>(companyOverrideId, UpdateCompanyOverrideRequestBody { ... }) -> WithRawResponseTask&lt;UpdateCompanyOverrideResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.UpdateCompanyOverrideAsync(
    "company_override_id",
    new UpdateCompanyOverrideRequestBody { ValueType = EntitlementValueType.Boolean }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyOverrideId:** `string` — company_override_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateCompanyOverrideRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">DeleteCompanyOverrideAsync</a>(companyOverrideId) -> WithRawResponseTask&lt;DeleteCompanyOverrideResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.DeleteCompanyOverrideAsync("company_override_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyOverrideId:** `string` — company_override_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">CountCompanyOverridesAsync</a>(CountCompanyOverridesRequest { ... }) -> WithRawResponseTask&lt;CountCompanyOverridesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.CountCompanyOverridesAsync(
    new CountCompanyOverridesRequest
    {
        CompanyId = "company_id",
        CompanyIds = new List<string>() { "company_ids" },
        FeatureId = "feature_id",
        FeatureIds = new List<string>() { "feature_ids" },
        Ids = new List<string>() { "ids" },
        WithoutExpired = true,
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountCompanyOverridesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">ListFeatureCompaniesAsync</a>(ListFeatureCompaniesRequest { ... }) -> WithRawResponseTask&lt;ListFeatureCompaniesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.ListFeatureCompaniesAsync(
    new ListFeatureCompaniesRequest
    {
        FeatureId = "feature_id",
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListFeatureCompaniesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">CountFeatureCompaniesAsync</a>(CountFeatureCompaniesRequest { ... }) -> WithRawResponseTask&lt;CountFeatureCompaniesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.CountFeatureCompaniesAsync(
    new CountFeatureCompaniesRequest
    {
        FeatureId = "feature_id",
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountFeatureCompaniesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">ListFeatureUsageAsync</a>(ListFeatureUsageRequest { ... }) -> WithRawResponseTask&lt;ListFeatureUsageResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.ListFeatureUsageAsync(
    new ListFeatureUsageRequest
    {
        CompanyId = "company_id",
        FeatureIds = new List<string>() { "feature_ids" },
        IncludeUsageAggregation = true,
        ManagedBy = BillingProviderType.Metronome,
        Q = "q",
        WithoutNegativeEntitlements = true,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListFeatureUsageRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">ListFeatureUsageByChildrenAsync</a>(ListFeatureUsageByChildrenRequest { ... }) -> WithRawResponseTask&lt;ListFeatureUsageByChildrenResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.ListFeatureUsageByChildrenAsync(
    new ListFeatureUsageByChildrenRequest
    {
        FeatureIds = new List<string>() { "feature_ids" },
        ParentId = "parent_id",
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListFeatureUsageByChildrenRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">CountFeatureUsageByChildrenAsync</a>(CountFeatureUsageByChildrenRequest { ... }) -> WithRawResponseTask&lt;CountFeatureUsageByChildrenResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.CountFeatureUsageByChildrenAsync(
    new CountFeatureUsageByChildrenRequest
    {
        FeatureIds = new List<string>() { "feature_ids" },
        ParentId = "parent_id",
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountFeatureUsageByChildrenRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">ListFeatureUsageHistoryAsync</a>(ListFeatureUsageHistoryRequest { ... }) -> WithRawResponseTask&lt;ListFeatureUsageHistoryResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.ListFeatureUsageHistoryAsync(
    new ListFeatureUsageHistoryRequest
    {
        CompanyIds = new List<string>() { "company_ids" },
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        FeatureIds = new List<string>() { "feature_ids" },
        Granularity = TimeSeriesGranularity.Daily,
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListFeatureUsageHistoryRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">GetFeatureUsageTimeSeriesAsync</a>(GetFeatureUsageTimeSeriesRequest { ... }) -> WithRawResponseTask&lt;GetFeatureUsageTimeSeriesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.GetFeatureUsageTimeSeriesAsync(
    new GetFeatureUsageTimeSeriesRequest
    {
        CompanyId = "company_id",
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        FeatureId = "feature_id",
        Granularity = TimeSeriesGranularity.Daily,
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetFeatureUsageTimeSeriesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">CountFeatureUsageAsync</a>(CountFeatureUsageRequest { ... }) -> WithRawResponseTask&lt;CountFeatureUsageResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.CountFeatureUsageAsync(
    new CountFeatureUsageRequest
    {
        CompanyId = "company_id",
        FeatureIds = new List<string>() { "feature_ids" },
        IncludeUsageAggregation = true,
        ManagedBy = BillingProviderType.Metronome,
        Q = "q",
        WithoutNegativeEntitlements = true,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountFeatureUsageRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">ListFeatureUsersAsync</a>(ListFeatureUsersRequest { ... }) -> WithRawResponseTask&lt;ListFeatureUsersResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.ListFeatureUsersAsync(
    new ListFeatureUsersRequest
    {
        FeatureId = "feature_id",
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListFeatureUsersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">CountFeatureUsersAsync</a>(CountFeatureUsersRequest { ... }) -> WithRawResponseTask&lt;CountFeatureUsersResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.CountFeatureUsersAsync(
    new CountFeatureUsersRequest
    {
        FeatureId = "feature_id",
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountFeatureUsersRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">ListPlanEntitlementsAsync</a>(ListPlanEntitlementsRequest { ... }) -> WithRawResponseTask&lt;ListPlanEntitlementsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.ListPlanEntitlementsAsync(
    new ListPlanEntitlementsRequest
    {
        FeatureId = "feature_id",
        FeatureIds = new List<string>() { "feature_ids" },
        Ids = new List<string>() { "ids" },
        PlanId = "plan_id",
        PlanIds = new List<string>() { "plan_ids" },
        PlanVersionId = "plan_version_id",
        PlanVersionIds = new List<string>() { "plan_version_ids" },
        Q = "q",
        WithMeteredProducts = true,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListPlanEntitlementsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">CreatePlanEntitlementAsync</a>(CreatePlanEntitlementRequestBody { ... }) -> WithRawResponseTask&lt;CreatePlanEntitlementResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.CreatePlanEntitlementAsync(
    new CreatePlanEntitlementRequestBody
    {
        FeatureId = "feature_id",
        PlanId = "plan_id",
        ValueType = EntitlementValueType.Boolean,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreatePlanEntitlementRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">GetPlanEntitlementAsync</a>(planEntitlementId) -> WithRawResponseTask&lt;GetPlanEntitlementResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.GetPlanEntitlementAsync("plan_entitlement_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planEntitlementId:** `string` — plan_entitlement_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">UpdatePlanEntitlementAsync</a>(planEntitlementId, UpdatePlanEntitlementRequestBody { ... }) -> WithRawResponseTask&lt;UpdatePlanEntitlementResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.UpdatePlanEntitlementAsync(
    "plan_entitlement_id",
    new UpdatePlanEntitlementRequestBody { ValueType = EntitlementValueType.Boolean }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planEntitlementId:** `string` — plan_entitlement_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdatePlanEntitlementRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">DeletePlanEntitlementAsync</a>(planEntitlementId) -> WithRawResponseTask&lt;DeletePlanEntitlementResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.DeletePlanEntitlementAsync("plan_entitlement_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planEntitlementId:** `string` — plan_entitlement_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">UpsertPlanEntitlementForBillingProductAsync</a>(CreateBillingLinkedPlanEntitlementRequestBody { ... }) -> WithRawResponseTask&lt;UpsertPlanEntitlementForBillingProductResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.UpsertPlanEntitlementForBillingProductAsync(
    new CreateBillingLinkedPlanEntitlementRequestBody
    {
        BillingProvider = BillingProviderType.Metronome,
        ExternalResourceId = "external_resource_id",
        FeatureId = "feature_id",
        PlanId = "plan_id",
        ValueType = EntitlementValueType.Boolean,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateBillingLinkedPlanEntitlementRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">CountPlanEntitlementsAsync</a>(CountPlanEntitlementsRequest { ... }) -> WithRawResponseTask&lt;CountPlanEntitlementsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.CountPlanEntitlementsAsync(
    new CountPlanEntitlementsRequest
    {
        FeatureId = "feature_id",
        FeatureIds = new List<string>() { "feature_ids" },
        Ids = new List<string>() { "ids" },
        PlanId = "plan_id",
        PlanIds = new List<string>() { "plan_ids" },
        PlanVersionId = "plan_version_id",
        PlanVersionIds = new List<string>() { "plan_version_ids" },
        Q = "q",
        WithMeteredProducts = true,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountPlanEntitlementsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">DuplicatePlanEntitlementsAsync</a>(DuplicatePlanEntitlementsRequestBody { ... }) -> WithRawResponseTask&lt;DuplicatePlanEntitlementsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.DuplicatePlanEntitlementsAsync(
    new DuplicatePlanEntitlementsRequestBody
    {
        SourcePlanId = "source_plan_id",
        TargetPlanId = "target_plan_id",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `DuplicatePlanEntitlementsRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">GetFeatureUsageByCompanyAsync</a>(GetFeatureUsageByCompanyRequest { ... }) -> WithRawResponseTask&lt;GetFeatureUsageByCompanyResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.GetFeatureUsageByCompanyAsync(
    new GetFeatureUsageByCompanyRequest
    {
        Keys = new Dictionary<string, string>() { { "keys", "keys" } },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetFeatureUsageByCompanyRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">GetUserUsageByCompanyAsync</a>(GetUserUsageByCompanyRequest { ... }) -> WithRawResponseTask&lt;GetUserUsageByCompanyResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.GetUserUsageByCompanyAsync(
    new GetUserUsageByCompanyRequest
    {
        CompanyId = "company_id",
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        FeatureId = "feature_id",
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetUserUsageByCompanyRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">GetCompanyUserUsageMetricsAsync</a>(GetCompanyUserUsageMetricsRequest { ... }) -> WithRawResponseTask&lt;GetCompanyUserUsageMetricsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.GetCompanyUserUsageMetricsAsync(
    new GetCompanyUserUsageMetricsRequest
    {
        CompanyId = "company_id",
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetCompanyUserUsageMetricsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">ListCompanyUserUsageAsync</a>(ListCompanyUserUsageRequest { ... }) -> WithRawResponseTask&lt;ListCompanyUserUsageResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.ListCompanyUserUsageAsync(
    new ListCompanyUserUsageRequest
    {
        CompanyId = "company_id",
        Currency = Currency.Aed,
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        FeatureId = "feature_id",
        Metric = UserUsageMetric.Cost,
        Limit = 1000000,
        Offset = 1000000,
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCompanyUserUsageRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">CountCompanyUserUsageAsync</a>(CountCompanyUserUsageRequest { ... }) -> WithRawResponseTask&lt;CountCompanyUserUsageResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.CountCompanyUserUsageAsync(
    new CountCompanyUserUsageRequest
    {
        CompanyId = "company_id",
        Currency = Currency.Aed,
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        FeatureId = "feature_id",
        Metric = UserUsageMetric.Cost,
        Limit = 1000000,
        Offset = 1000000,
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountCompanyUserUsageRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Entitlements.<a href="/src/SchematicHQ.Client/Entitlements/EntitlementsClient.cs">GetUserUsageDetailAsync</a>(GetUserUsageDetailRequest { ... }) -> WithRawResponseTask&lt;GetUserUsageDetailResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Entitlements.GetUserUsageDetailAsync(
    new GetUserUsageDetailRequest
    {
        CompanyId = "company_id",
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        UserId = "user_id",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetUserUsageDetailRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## plans
<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">UpdateCompanyPlansAsync</a>(companyId, UpdateCompanyPlansRequestBody { ... }) -> WithRawResponseTask&lt;UpdateCompanyPlansResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.UpdateCompanyPlansAsync(
    "company_id",
    new UpdateCompanyPlansRequestBody { AddOnIds = new List<string>() { "add_on_ids" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**companyId:** `string` — company_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateCompanyPlansRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">ListCustomPlanBillingsAsync</a>(ListCustomPlanBillingsRequest { ... }) -> WithRawResponseTask&lt;ListCustomPlanBillingsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.ListCustomPlanBillingsAsync(
    new ListCustomPlanBillingsRequest
    {
        CompanyId = "company_id",
        PlanId = "plan_id",
        PlanVersionId = "plan_version_id",
        PlanBillingSource = PlanBillingSource.Amendment,
        PlanBillingSources = new List<PlanBillingSource>() { PlanBillingSource.Amendment },
        Status = CustomPlanBillingStatus.Active,
        Statuses = new List<CustomPlanBillingStatus>() { CustomPlanBillingStatus.Active },
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCustomPlanBillingsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">CancelScheduledCustomPlanBillingAsync</a>(customPlanBillingId, Dictionary&lt;string, object?&gt; { ... }) -> WithRawResponseTask&lt;CancelScheduledCustomPlanBillingResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.CancelScheduledCustomPlanBillingAsync(
    "custom_plan_billing_id",
    new Dictionary<string, object?>() { { "key", "value" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**customPlanBillingId:** `string` — custom_plan_billing_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `Dictionary<string, object?>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">MarkCustomPlanBillingPaidAsync</a>(customPlanBillingId, Dictionary&lt;string, object?&gt; { ... }) -> WithRawResponseTask&lt;MarkCustomPlanBillingPaidResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.MarkCustomPlanBillingPaidAsync(
    "custom_plan_billing_id",
    new Dictionary<string, object?>() { { "key", "value" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**customPlanBillingId:** `string` — custom_plan_billing_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `Dictionary<string, object?>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">RetryCustomPlanBillingAsync</a>(customPlanBillingId, RetryCustomPlanBillingRequestBody { ... }) -> WithRawResponseTask&lt;RetryCustomPlanBillingResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.RetryCustomPlanBillingAsync(
    "custom_plan_billing_id",
    new RetryCustomPlanBillingRequestBody { CustomerEmail = "customer_email" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**customPlanBillingId:** `string` — custom_plan_billing_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `RetryCustomPlanBillingRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">CreateCustomPlanAsync</a>(CreateCustomPlanRequestBody { ... }) -> WithRawResponseTask&lt;CreateCustomPlanResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.CreateCustomPlanAsync(
    new CreateCustomPlanRequestBody { CompanyId = "company_id", Name = "name" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateCustomPlanRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">ListPlansAsync</a>(ListPlansRequest { ... }) -> WithRawResponseTask&lt;ListPlansResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.ListPlansAsync(
    new ListPlansRequest
    {
        CompanyId = "company_id",
        CompanyScopedOnly = true,
        ExcludeCompanyScoped = true,
        ExcludeUnused = true,
        ForFallbackPlan = true,
        ForInitialPlan = true,
        ForTrialExpiryPlan = true,
        HasProductId = true,
        Ids = new List<string>() { "ids" },
        IncludeDraftVersions = true,
        PlanType = PlanType.Plan,
        Q = "q",
        ScopedToCompanyId = "scoped_to_company_id",
        WithEntitlements = true,
        WithPublishedVersion = true,
        WithoutEntitlementForIncludeDrafts = true,
        WithoutEntitlementFor = "without_entitlement_for",
        WithoutPaidProductId = true,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListPlansRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">CreatePlanAsync</a>(CreatePlanRequestBody { ... }) -> WithRawResponseTask&lt;CreatePlanResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.CreatePlanAsync(
    new CreatePlanRequestBody { Name = "name", PlanType = PlanType.Plan }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreatePlanRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">GetPlanAsync</a>(planId, GetPlanRequest { ... }) -> WithRawResponseTask&lt;GetPlanResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.GetPlanAsync(
    "plan_id",
    new GetPlanRequest { PlanVersionId = "plan_version_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planId:** `string` — plan_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetPlanRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">UpdatePlanAsync</a>(planId, UpdatePlanRequestBody { ... }) -> WithRawResponseTask&lt;UpdatePlanResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.UpdatePlanAsync("plan_id", new UpdatePlanRequestBody { Name = "name" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planId:** `string` — plan_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdatePlanRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">DeletePlanAsync</a>(planId) -> WithRawResponseTask&lt;DeletePlanResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.DeletePlanAsync("plan_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planId:** `string` — plan_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">UpsertBillingProductPlanAsync</a>(planId, UpsertBillingProductRequestBody { ... }) -> WithRawResponseTask&lt;UpsertBillingProductPlanResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.UpsertBillingProductPlanAsync(
    "plan_id",
    new UpsertBillingProductRequestBody { ChargeType = ChargeType.Free, IsTrialable = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planId:** `string` — plan_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpsertBillingProductRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">UpsertPlanForBillingProductAsync</a>(CreateBillingLinkedPlanRequestBody { ... }) -> WithRawResponseTask&lt;UpsertPlanForBillingProductResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.UpsertPlanForBillingProductAsync(
    new CreateBillingLinkedPlanRequestBody
    {
        BillingProvider = BillingProviderType.Metronome,
        ExternalResourceId = "external_resource_id",
        Name = "name",
        PlanType = PlanType.Plan,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateBillingLinkedPlanRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">ListBillingProductMatchCompaniesAsync</a>(ListBillingProductMatchCompaniesRequest { ... }) -> WithRawResponseTask&lt;ListBillingProductMatchCompaniesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.ListBillingProductMatchCompaniesAsync(
    new ListBillingProductMatchCompaniesRequest
    {
        PlanId = "plan_id",
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListBillingProductMatchCompaniesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">CountBillingProductMatchCompaniesAsync</a>(CountBillingProductMatchCompaniesRequest { ... }) -> WithRawResponseTask&lt;CountBillingProductMatchCompaniesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.CountBillingProductMatchCompaniesAsync(
    new CountBillingProductMatchCompaniesRequest
    {
        PlanId = "plan_id",
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountBillingProductMatchCompaniesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">CountPlansAsync</a>(CountPlansRequest { ... }) -> WithRawResponseTask&lt;CountPlansResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.CountPlansAsync(
    new CountPlansRequest
    {
        CompanyId = "company_id",
        CompanyScopedOnly = true,
        ExcludeCompanyScoped = true,
        ExcludeUnused = true,
        ForFallbackPlan = true,
        ForInitialPlan = true,
        ForTrialExpiryPlan = true,
        HasProductId = true,
        Ids = new List<string>() { "ids" },
        IncludeDraftVersions = true,
        PlanType = PlanType.Plan,
        Q = "q",
        ScopedToCompanyId = "scoped_to_company_id",
        WithEntitlements = true,
        WithPublishedVersion = true,
        WithoutEntitlementForIncludeDrafts = true,
        WithoutEntitlementFor = "without_entitlement_for",
        WithoutPaidProductId = true,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountPlansRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">ListPlanIssuesAsync</a>(ListPlanIssuesRequest { ... }) -> WithRawResponseTask&lt;ListPlanIssuesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.ListPlanIssuesAsync(
    new ListPlanIssuesRequest { PlanId = "plan_id", PlanVersionId = "plan_version_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListPlanIssuesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">DeletePlanVersionAsync</a>(planVersionId, DeletePlanVersionRequest { ... }) -> WithRawResponseTask&lt;DeletePlanVersionResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.DeletePlanVersionAsync(
    "plan_version_id",
    new DeletePlanVersionRequest { PromoteArchivedVersion = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planVersionId:** `string` — plan_version_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeletePlanVersionRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">GetPlanVersionDiffAsync</a>(planVersionId, GetPlanVersionDiffRequest { ... }) -> WithRawResponseTask&lt;GetPlanVersionDiffResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.GetPlanVersionDiffAsync(
    "plan_version_id",
    new GetPlanVersionDiffRequest { Against = "against" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planVersionId:** `string` — plan_version_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetPlanVersionDiffRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">PreviewNativePublishAsync</a>(planVersionId, PublishPlanVersionRequestBody { ... }) -> WithRawResponseTask&lt;PreviewNativePublishResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.PreviewNativePublishAsync(
    "plan_version_id",
    new PublishPlanVersionRequestBody
    {
        ExcludedCompanyIds = new List<string>() { "excluded_company_ids" },
        MigrationStrategy = PlanVersionMigrationStrategy.EndOfBillingPeriod,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planVersionId:** `string` — plan_version_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `PublishPlanVersionRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">PublishPlanVersionAsync</a>(planVersionId, PublishPlanVersionRequestBody { ... }) -> WithRawResponseTask&lt;PublishPlanVersionResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.PublishPlanVersionAsync(
    "plan_version_id",
    new PublishPlanVersionRequestBody
    {
        ExcludedCompanyIds = new List<string>() { "excluded_company_ids" },
        MigrationStrategy = PlanVersionMigrationStrategy.EndOfBillingPeriod,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planVersionId:** `string` — plan_version_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `PublishPlanVersionRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plans.<a href="/src/SchematicHQ.Client/Plans/PlansClient.cs">PreviewPublishPlanVersionAsync</a>(planVersionId, PublishPlanVersionRequestBody { ... }) -> WithRawResponseTask&lt;PreviewPublishPlanVersionResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plans.PreviewPublishPlanVersionAsync(
    "plan_version_id",
    new PublishPlanVersionRequestBody
    {
        ExcludedCompanyIds = new List<string>() { "excluded_company_ids" },
        MigrationStrategy = PlanVersionMigrationStrategy.EndOfBillingPeriod,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planVersionId:** `string` — plan_version_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `PublishPlanVersionRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## components
<details><summary><code>client.Components.<a href="/src/SchematicHQ.Client/Components/ComponentsClient.cs">ListComponentsAsync</a>(ListComponentsRequest { ... }) -> WithRawResponseTask&lt;ListComponentsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Components.ListComponentsAsync(
    new ListComponentsRequest
    {
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListComponentsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Components.<a href="/src/SchematicHQ.Client/Components/ComponentsClient.cs">CreateComponentAsync</a>(CreateComponentRequestBody { ... }) -> WithRawResponseTask&lt;CreateComponentResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Components.CreateComponentAsync(
    new CreateComponentRequestBody { EntityType = ComponentEntityType.Billing, Name = "name" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateComponentRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Components.<a href="/src/SchematicHQ.Client/Components/ComponentsClient.cs">GetComponentAsync</a>(componentId) -> WithRawResponseTask&lt;GetComponentResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Components.GetComponentAsync("component_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**componentId:** `string` — component_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Components.<a href="/src/SchematicHQ.Client/Components/ComponentsClient.cs">UpdateComponentAsync</a>(componentId, UpdateComponentRequestBody { ... }) -> WithRawResponseTask&lt;UpdateComponentResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Components.UpdateComponentAsync("component_id", new UpdateComponentRequestBody());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**componentId:** `string` — component_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateComponentRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Components.<a href="/src/SchematicHQ.Client/Components/ComponentsClient.cs">DeleteComponentAsync</a>(componentId) -> WithRawResponseTask&lt;DeleteComponentResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Components.DeleteComponentAsync("component_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**componentId:** `string` — component_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Components.<a href="/src/SchematicHQ.Client/Components/ComponentsClient.cs">BindCatalogAsync</a>(componentId, BindCatalogRequestBody { ... }) -> WithRawResponseTask&lt;BindCatalogResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Components.BindCatalogAsync("component_id", new BindCatalogRequestBody());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**componentId:** `string` — component_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `BindCatalogRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Components.<a href="/src/SchematicHQ.Client/Components/ComponentsClient.cs">CountComponentsAsync</a>(CountComponentsRequest { ... }) -> WithRawResponseTask&lt;CountComponentsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Components.CountComponentsAsync(
    new CountComponentsRequest
    {
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountComponentsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Components.<a href="/src/SchematicHQ.Client/Components/ComponentsClient.cs">PreviewComponentDataAsync</a>(PreviewComponentDataRequest { ... }) -> WithRawResponseTask&lt;PreviewComponentDataResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Components.PreviewComponentDataAsync(
    new PreviewComponentDataRequest { CompanyId = "company_id", ComponentId = "component_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PreviewComponentDataRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## planbundle
<details><summary><code>client.Planbundle.<a href="/src/SchematicHQ.Client/Planbundle/PlanbundleClient.cs">CreateCustomPlanBundleAsync</a>(CreateCustomPlanBundleRequestBody { ... }) -> WithRawResponseTask&lt;CreateCustomPlanBundleResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planbundle.CreateCustomPlanBundleAsync(
    new CreateCustomPlanBundleRequestBody
    {
        BillingProduct = new UpsertBillingProductRequestBody
        {
            ChargeType = ChargeType.Free,
            IsTrialable = true,
        },
        Entitlements = new List<PlanBundleEntitlementRequestBody>()
        {
            new PlanBundleEntitlementRequestBody { Action = PlanBundleAction.Create },
        },
        Plan = new CreateCustomPlanBundlePlanRequestBody
        {
            CompanyId = "company_id",
            Name = "name",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateCustomPlanBundleRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Planbundle.<a href="/src/SchematicHQ.Client/Planbundle/PlanbundleClient.cs">CreatePlanBundleAsync</a>(CreatePlanBundleRequestBody { ... }) -> WithRawResponseTask&lt;CreatePlanBundleResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planbundle.CreatePlanBundleAsync(
    new CreatePlanBundleRequestBody
    {
        Entitlements = new List<PlanBundleEntitlementRequestBody>()
        {
            new PlanBundleEntitlementRequestBody { Action = PlanBundleAction.Create },
        },
        Plan = new CreatePlanRequestBody { Name = "name", PlanType = PlanType.Plan },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreatePlanBundleRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Planbundle.<a href="/src/SchematicHQ.Client/Planbundle/PlanbundleClient.cs">UpdatePlanBundleAsync</a>(planId, UpdatePlanBundleRequestBody { ... }) -> WithRawResponseTask&lt;UpdatePlanBundleResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planbundle.UpdatePlanBundleAsync(
    "plan_id",
    new UpdatePlanBundleRequestBody
    {
        Entitlements = new List<PlanBundleEntitlementRequestBody>()
        {
            new PlanBundleEntitlementRequestBody { Action = PlanBundleAction.Create },
        },
        Plan = new UpdatePlanRequestBody { Name = "name" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planId:** `string` — plan_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdatePlanBundleRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## customplangrouprollouts
<details><summary><code>client.Customplangrouprollouts.<a href="/src/SchematicHQ.Client/Customplangrouprollouts/CustomplangrouprolloutsClient.cs">ListGroupRolloutsAsync</a>(ListGroupRolloutsRequest { ... }) -> WithRawResponseTask&lt;ListGroupRolloutsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Customplangrouprollouts.ListGroupRolloutsAsync(
    new ListGroupRolloutsRequest { PlanId = "plan_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListGroupRolloutsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Customplangrouprollouts.<a href="/src/SchematicHQ.Client/Customplangrouprollouts/CustomplangrouprolloutsClient.cs">GetGroupRolloutAsync</a>(customPlanGroupRolloutId) -> WithRawResponseTask&lt;GetGroupRolloutResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Customplangrouprollouts.GetGroupRolloutAsync("custom_plan_group_rollout_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**customPlanGroupRolloutId:** `string` — custom_plan_group_rollout_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Customplangrouprollouts.<a href="/src/SchematicHQ.Client/Customplangrouprollouts/CustomplangrouprolloutsClient.cs">CopyCustomPlanAsync</a>(planId, CopyCustomPlanRequestBody { ... }) -> WithRawResponseTask&lt;CopyCustomPlanResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Customplangrouprollouts.CopyCustomPlanAsync(
    "plan_id",
    new CopyCustomPlanRequestBody { CompanyId = "company_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planId:** `string` — plan_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `CopyCustomPlanRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Customplangrouprollouts.<a href="/src/SchematicHQ.Client/Customplangrouprollouts/CustomplangrouprolloutsClient.cs">PreviewGroupRolloutAsync</a>(planId, PreviewGroupRolloutRequest { ... }) -> WithRawResponseTask&lt;PreviewGroupRolloutResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Customplangrouprollouts.PreviewGroupRolloutAsync(
    "plan_id",
    new PreviewGroupRolloutRequest
    {
        FromPlanVersionId = "from_plan_version_id",
        ToPlanVersionId = "to_plan_version_id",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planId:** `string` — plan_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `PreviewGroupRolloutRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Customplangrouprollouts.<a href="/src/SchematicHQ.Client/Customplangrouprollouts/CustomplangrouprolloutsClient.cs">StartGroupRolloutAsync</a>(planId, StartGroupRolloutRequestBody { ... }) -> WithRawResponseTask&lt;StartGroupRolloutResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Customplangrouprollouts.StartGroupRolloutAsync(
    "plan_id",
    new StartGroupRolloutRequestBody
    {
        ExcludedCompanyIds = new List<string>() { "excluded_company_ids" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planId:** `string` — plan_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `StartGroupRolloutRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## dataexports
<details><summary><code>client.Dataexports.<a href="/src/SchematicHQ.Client/Dataexports/DataexportsClient.cs">ListDataExportsAsync</a>(ListDataExportsRequest { ... }) -> WithRawResponseTask&lt;ListDataExportsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Dataexports.ListDataExportsAsync(
    new ListDataExportsRequest
    {
        ExportType = DataExportType.AuditLog,
        Status = DataExportStatus.Failure,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListDataExportsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Dataexports.<a href="/src/SchematicHQ.Client/Dataexports/DataexportsClient.cs">CreateDataExportAsync</a>(CreateDataExportRequestBody { ... }) -> WithRawResponseTask&lt;CreateDataExportResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Dataexports.CreateDataExportAsync(
    new CreateDataExportRequestBody
    {
        ExportType = DataExportType.AuditLog,
        OutputFileType = DataExportOutputFileType.Csv,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateDataExportRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Dataexports.<a href="/src/SchematicHQ.Client/Dataexports/DataexportsClient.cs">GetDataExportAsync</a>(dataExportId) -> WithRawResponseTask&lt;GetDataExportResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Dataexports.GetDataExportAsync("data_export_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**dataExportId:** `string` — data_export_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Dataexports.<a href="/src/SchematicHQ.Client/Dataexports/DataexportsClient.cs">GetDataExportArtifactAsync</a>(dataExportId) -> WithRawResponseTask&lt;Stream&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Dataexports.GetDataExportArtifactAsync("data_export_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**dataExportId:** `string` — data_export_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## events
<details><summary><code>client.Events.<a href="/src/SchematicHQ.Client/Events/EventsClient.cs">CreateEventBatchAsync</a>(CreateEventBatchRequestBody { ... }) -> WithRawResponseTask&lt;CreateEventBatchResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.CreateEventBatchAsync(
    new CreateEventBatchRequestBody
    {
        Events = new List<CreateEventRequestBody>()
        {
            new CreateEventRequestBody { EventType = EventType.FlagCheck },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateEventBatchRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/SchematicHQ.Client/Events/EventsClient.cs">GetEventSummariesAsync</a>(GetEventSummariesRequest { ... }) -> WithRawResponseTask&lt;GetEventSummariesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.GetEventSummariesAsync(
    new GetEventSummariesRequest
    {
        Q = "q",
        EventSubtypes = new List<string>() { "event_subtypes" },
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetEventSummariesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/SchematicHQ.Client/Events/EventsClient.cs">ListEventsAsync</a>(ListEventsRequest { ... }) -> WithRawResponseTask&lt;ListEventsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.ListEventsAsync(
    new ListEventsRequest
    {
        CompanyId = "company_id",
        EventSubtype = "event_subtype",
        EventTypes = new List<EventType>() { EventType.FlagCheck },
        FlagId = "flag_id",
        IdempotencyKey = "idempotency_key",
        UserId = "user_id",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListEventsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/SchematicHQ.Client/Events/EventsClient.cs">CreateEventAsync</a>(CreateEventRequestBody { ... }) -> WithRawResponseTask&lt;CreateEventResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.CreateEventAsync(
    new CreateEventRequestBody { EventType = EventType.FlagCheck }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateEventRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/SchematicHQ.Client/Events/EventsClient.cs">GetEventAsync</a>(eventId) -> WithRawResponseTask&lt;GetEventResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.GetEventAsync("event_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**eventId:** `string` — event_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/SchematicHQ.Client/Events/EventsClient.cs">GetInferenceCostAsync</a>(GetInferenceCostRequest { ... }) -> WithRawResponseTask&lt;GetInferenceCostResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.GetInferenceCostAsync(
    new GetInferenceCostRequest
    {
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetInferenceCostRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/SchematicHQ.Client/Events/EventsClient.cs">ListInferenceCostRatesAsync</a>(ListInferenceCostRatesRequest { ... }) -> WithRawResponseTask&lt;ListInferenceCostRatesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.ListInferenceCostRatesAsync(
    new ListInferenceCostRatesRequest
    {
        Provider = "provider",
        ResponseModel = "response_model",
        Scope = InferenceCostRateScope.Account,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListInferenceCostRatesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/SchematicHQ.Client/Events/EventsClient.cs">ListAccountInferenceCostRatesAsync</a>(ListAccountInferenceCostRatesRequest { ... }) -> WithRawResponseTask&lt;ListAccountInferenceCostRatesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.ListAccountInferenceCostRatesAsync(
    new ListAccountInferenceCostRatesRequest
    {
        Provider = "provider",
        ResponseModel = "response_model",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListAccountInferenceCostRatesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/SchematicHQ.Client/Events/EventsClient.cs">CreateAccountInferenceCostRateAsync</a>(CreateAccountInferenceCostRateRequestBody { ... }) -> WithRawResponseTask&lt;CreateAccountInferenceCostRateResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.CreateAccountInferenceCostRateAsync(
    new CreateAccountInferenceCostRateRequestBody
    {
        Provider = "provider",
        Rates = new Dictionary<string, double>() { { "key", 1.1 } },
        ResponseModel = "response_model",
        StartingAt = new DateTime(2024, 01, 15, 09, 30, 00, 000),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateAccountInferenceCostRateRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/SchematicHQ.Client/Events/EventsClient.cs">UpdateAccountInferenceCostRateAsync</a>(inferenceRateSheetId, UpdateAccountInferenceCostRateRequestBody { ... }) -> WithRawResponseTask&lt;UpdateAccountInferenceCostRateResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.UpdateAccountInferenceCostRateAsync(
    "inference_rate_sheet_id",
    new UpdateAccountInferenceCostRateRequestBody
    {
        Rates = new Dictionary<string, double>() { { "key", 1.1 } },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**inferenceRateSheetId:** `string` — inference_rate_sheet_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateAccountInferenceCostRateRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/SchematicHQ.Client/Events/EventsClient.cs">DeleteAccountInferenceCostRateAsync</a>(inferenceRateSheetId) -> WithRawResponseTask&lt;DeleteAccountInferenceCostRateResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.DeleteAccountInferenceCostRateAsync("inference_rate_sheet_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**inferenceRateSheetId:** `string` — inference_rate_sheet_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/SchematicHQ.Client/Events/EventsClient.cs">GetOtlpEnvironmentSettingsAsync</a>() -> WithRawResponseTask&lt;GetOtlpEnvironmentSettingsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.GetOtlpEnvironmentSettingsAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/SchematicHQ.Client/Events/EventsClient.cs">UpsertOtlpEnvironmentSettingsAsync</a>(UpsertOtlpEnvironmentSettingsRequestBody { ... }) -> WithRawResponseTask&lt;UpsertOtlpEnvironmentSettingsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.UpsertOtlpEnvironmentSettingsAsync(
    new UpsertOtlpEnvironmentSettingsRequestBody { ToolEventsEnabled = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpsertOtlpEnvironmentSettingsRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/SchematicHQ.Client/Events/EventsClient.cs">DeleteOtlpEnvironmentSettingsAsync</a>() -> WithRawResponseTask&lt;DeleteOtlpEnvironmentSettingsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.DeleteOtlpEnvironmentSettingsAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Events.<a href="/src/SchematicHQ.Client/Events/EventsClient.cs">GetSegmentIntegrationStatusAsync</a>() -> WithRawResponseTask&lt;GetSegmentIntegrationStatusResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Events.GetSegmentIntegrationStatusAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## features
<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">ListFeaturesAsync</a>(ListFeaturesRequest { ... }) -> WithRawResponseTask&lt;ListFeaturesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.ListFeaturesAsync(
    new ListFeaturesRequest
    {
        BooleanRequireEvent = true,
        FeatureType = new List<FeatureType>() { FeatureType.Boolean },
        Ids = new List<string>() { "ids" },
        ManagedBy = BillingProviderType.Metronome,
        PlanVersionId = "plan_version_id",
        Q = "q",
        WithoutCompanyOverrideFor = "without_company_override_for",
        WithoutPlanEntitlementFor = "without_plan_entitlement_for",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListFeaturesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">CreateFeatureAsync</a>(CreateFeatureRequestBody { ... }) -> WithRawResponseTask&lt;CreateFeatureResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.CreateFeatureAsync(
    new CreateFeatureRequestBody
    {
        Description = "description",
        FeatureType = FeatureType.Boolean,
        Name = "name",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateFeatureRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">GetFeatureAsync</a>(featureId) -> WithRawResponseTask&lt;GetFeatureResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.GetFeatureAsync("feature_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**featureId:** `string` — feature_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">UpdateFeatureAsync</a>(featureId, UpdateFeatureRequestBody { ... }) -> WithRawResponseTask&lt;UpdateFeatureResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.UpdateFeatureAsync("feature_id", new UpdateFeatureRequestBody());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**featureId:** `string` — feature_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateFeatureRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">DeleteFeatureAsync</a>(featureId) -> WithRawResponseTask&lt;DeleteFeatureResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.DeleteFeatureAsync("feature_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**featureId:** `string` — feature_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">UpsertFeatureForBillingProductAsync</a>(CreateBillingLinkedFeatureRequestBody { ... }) -> WithRawResponseTask&lt;UpsertFeatureForBillingProductResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.UpsertFeatureForBillingProductAsync(
    new CreateBillingLinkedFeatureRequestBody
    {
        BillingProvider = BillingProviderType.Metronome,
        Description = "description",
        ExternalResourceId = "external_resource_id",
        FeatureType = FeatureType.Boolean,
        Name = "name",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateBillingLinkedFeatureRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">CountFeaturesAsync</a>(CountFeaturesRequest { ... }) -> WithRawResponseTask&lt;CountFeaturesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.CountFeaturesAsync(
    new CountFeaturesRequest
    {
        BooleanRequireEvent = true,
        FeatureType = new List<FeatureType>() { FeatureType.Boolean },
        Ids = new List<string>() { "ids" },
        ManagedBy = BillingProviderType.Metronome,
        PlanVersionId = "plan_version_id",
        Q = "q",
        WithoutCompanyOverrideFor = "without_company_override_for",
        WithoutPlanEntitlementFor = "without_plan_entitlement_for",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountFeaturesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">ListFlagsAsync</a>(ListFlagsRequest { ... }) -> WithRawResponseTask&lt;ListFlagsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.ListFlagsAsync(
    new ListFlagsRequest
    {
        FeatureId = "feature_id",
        Ids = new List<string>() { "ids" },
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListFlagsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">CreateFlagAsync</a>(CreateFlagRequestBody { ... }) -> WithRawResponseTask&lt;CreateFlagResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.CreateFlagAsync(
    new CreateFlagRequestBody
    {
        Description = "description",
        FlagType = "boolean",
        Key = "key",
        Name = "name",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateFlagRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">GetFlagAsync</a>(flagId) -> WithRawResponseTask&lt;GetFlagResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.GetFlagAsync("flag_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**flagId:** `string` — flag_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">UpdateFlagAsync</a>(flagId, CreateFlagRequestBody { ... }) -> WithRawResponseTask&lt;UpdateFlagResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.UpdateFlagAsync(
    "flag_id",
    new CreateFlagRequestBody
    {
        Description = "description",
        FlagType = "boolean",
        Key = "key",
        Name = "name",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**flagId:** `string` — flag_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateFlagRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">DeleteFlagAsync</a>(flagId) -> WithRawResponseTask&lt;DeleteFlagResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.DeleteFlagAsync("flag_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**flagId:** `string` — flag_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">UpdateFlagRulesAsync</a>(flagId, UpdateFlagRulesRequestBody { ... }) -> WithRawResponseTask&lt;UpdateFlagRulesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.UpdateFlagRulesAsync(
    "flag_id",
    new UpdateFlagRulesRequestBody
    {
        Rules = new List<CreateOrUpdateRuleRequestBody>()
        {
            new CreateOrUpdateRuleRequestBody
            {
                ConditionGroups = new List<CreateOrUpdateConditionGroupRequestBody>()
                {
                    new CreateOrUpdateConditionGroupRequestBody
                    {
                        Conditions = new List<CreateOrUpdateConditionRequestBody>()
                        {
                            new CreateOrUpdateConditionRequestBody
                            {
                                ConditionType = ConditionType.BasePlan,
                                Operator = ComparableOperator.Eq,
                                ResourceIds = new List<string>() { "resource_ids" },
                            },
                        },
                    },
                },
                Conditions = new List<CreateOrUpdateConditionRequestBody>()
                {
                    new CreateOrUpdateConditionRequestBody
                    {
                        ConditionType = ConditionType.BasePlan,
                        Operator = ComparableOperator.Eq,
                        ResourceIds = new List<string>() { "resource_ids" },
                    },
                },
                Name = "name",
                Priority = 1000000,
                Value = true,
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**flagId:** `string` — flag_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateFlagRulesRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">CheckFlagAsync</a>(key, CheckFlagRequestBody { ... }) -> WithRawResponseTask&lt;CheckFlagResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.CheckFlagAsync("key", new CheckFlagRequestBody());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**key:** `string` — key
    
</dd>
</dl>

<dl>
<dd>

**request:** `CheckFlagRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">CheckAndReserveFlagAsync</a>(key, CheckAndReserveFlagRequestBody { ... }) -> WithRawResponseTask&lt;CheckAndReserveFlagResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.CheckAndReserveFlagAsync("key", new CheckAndReserveFlagRequestBody());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**key:** `string` — key
    
</dd>
</dl>

<dl>
<dd>

**request:** `CheckAndReserveFlagRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">CheckFlagsAsync</a>(CheckFlagRequestBody { ... }) -> WithRawResponseTask&lt;CheckFlagsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.CheckFlagsAsync(new CheckFlagRequestBody());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CheckFlagRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">CheckFlagsBulkAsync</a>(CheckFlagsBulkRequestBody { ... }) -> WithRawResponseTask&lt;CheckFlagsBulkResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.CheckFlagsBulkAsync(
    new CheckFlagsBulkRequestBody
    {
        Contexts = new List<CheckFlagRequestBody>() { new CheckFlagRequestBody() },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CheckFlagsBulkRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Features.<a href="/src/SchematicHQ.Client/Features/FeaturesClient.cs">CountFlagsAsync</a>(CountFlagsRequest { ... }) -> WithRawResponseTask&lt;CountFlagsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Features.CountFlagsAsync(
    new CountFlagsRequest
    {
        FeatureId = "feature_id",
        Ids = new List<string>() { "ids" },
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountFlagsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## insights
<details><summary><code>client.Insights.<a href="/src/SchematicHQ.Client/Insights/InsightsClient.cs">GetActivityAsync</a>(GetActivityRequest { ... }) -> WithRawResponseTask&lt;GetActivityResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Insights.GetActivityAsync(new GetActivityRequest { Limit = 1000000 });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetActivityRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Insights.<a href="/src/SchematicHQ.Client/Insights/InsightsClient.cs">GetEnvironmentFeatureUsageTimeSeriesAsync</a>(GetEnvironmentFeatureUsageTimeSeriesRequest { ... }) -> WithRawResponseTask&lt;GetEnvironmentFeatureUsageTimeSeriesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Insights.GetEnvironmentFeatureUsageTimeSeriesAsync(
    new GetEnvironmentFeatureUsageTimeSeriesRequest
    {
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        FeatureId = "feature_id",
        Granularity = TimeSeriesGranularity.Daily,
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetEnvironmentFeatureUsageTimeSeriesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Insights.<a href="/src/SchematicHQ.Client/Insights/InsightsClient.cs">GetPlanGrowthAsync</a>(GetPlanGrowthRequest { ... }) -> WithRawResponseTask&lt;GetPlanGrowthResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Insights.GetPlanGrowthAsync(new GetPlanGrowthRequest { Months = 1000000 });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetPlanGrowthRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Insights.<a href="/src/SchematicHQ.Client/Insights/InsightsClient.cs">GetSummaryAsync</a>() -> WithRawResponseTask&lt;GetSummaryResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Insights.GetSummaryAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Insights.<a href="/src/SchematicHQ.Client/Insights/InsightsClient.cs">GetTopFeaturesByUsageAsync</a>(GetTopFeaturesByUsageRequest { ... }) -> WithRawResponseTask&lt;GetTopFeaturesByUsageResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Insights.GetTopFeaturesByUsageAsync(
    new GetTopFeaturesByUsageRequest
    {
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        Limit = 1000000,
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetTopFeaturesByUsageRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Insights.<a href="/src/SchematicHQ.Client/Insights/InsightsClient.cs">GetEnvironmentTraitUsageTimeSeriesAsync</a>(GetEnvironmentTraitUsageTimeSeriesRequest { ... }) -> WithRawResponseTask&lt;GetEnvironmentTraitUsageTimeSeriesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Insights.GetEnvironmentTraitUsageTimeSeriesAsync(
    new GetEnvironmentTraitUsageTimeSeriesRequest
    {
        EndTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        FeatureId = "feature_id",
        Granularity = TimeSeriesGranularity.Daily,
        StartTime = new DateTime(2024, 01, 15, 09, 30, 00, 000),
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetEnvironmentTraitUsageTimeSeriesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## integrationsapi
<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">RunIntegrationAsync</a>(integrationId) -> WithRawResponseTask&lt;RunIntegrationResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.RunIntegrationAsync("integration_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**integrationId:** `string` — integration_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">RunIntegrationPartialAsync</a>(integrationId, RunIntegrationPartialRequestBody { ... }) -> WithRawResponseTask&lt;RunIntegrationPartialResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.RunIntegrationPartialAsync(
    "integration_id",
    new RunIntegrationPartialRequestBody { ResourceTypes = new List<string>() { "resource_types" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**integrationId:** `string` — integration_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `RunIntegrationPartialRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">ListIntegrationsAsync</a>(ListIntegrationsRequest { ... }) -> WithRawResponseTask&lt;ListIntegrationsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.ListIntegrationsAsync(
    new ListIntegrationsRequest
    {
        BillingOnly = true,
        ExcludeIds = new List<string>() { "exclude_ids" },
        Id = "id",
        State = IntegrationState.Active,
        Type = IntegrationType.Clerk,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListIntegrationsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">GetIntegrationWebhookUrlAsync</a>(type) -> WithRawResponseTask&lt;GetIntegrationWebhookUrlResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.GetIntegrationWebhookUrlAsync("type");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**type:** `string` — type
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">InstallIntegrationAsync</a>(InstallIntegrationRequestBody { ... }) -> WithRawResponseTask&lt;InstallIntegrationResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.InstallIntegrationAsync(
    new InstallIntegrationRequestBody { Type = IntegrationType.Clerk }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `InstallIntegrationRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">StartDataImportAsync</a>(StartDataImportRequestBody { ... }) -> WithRawResponseTask&lt;StartDataImportResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.StartDataImportAsync(
    new StartDataImportRequestBody { IntegrationId = "integration_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `StartDataImportRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">LoadSampleDataSetAsync</a>() -> WithRawResponseTask&lt;LoadSampleDataSetResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.LoadSampleDataSetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">SetStripePaymentsOnlyAsync</a>(SetStripePaymentsOnlyRequestBody { ... }) -> WithRawResponseTask&lt;SetStripePaymentsOnlyResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.SetStripePaymentsOnlyAsync(
    new SetStripePaymentsOnlyRequestBody { PaymentsOnly = null }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetStripePaymentsOnlyRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">GetStripeSandboxClaimLinkAsync</a>() -> WithRawResponseTask&lt;GetStripeSandboxClaimLinkResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.GetStripeSandboxClaimLinkAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">GetStripeSandboxKeysAsync</a>() -> WithRawResponseTask&lt;GetStripeSandboxKeysResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.GetStripeSandboxKeysAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">ClaimStripeSandboxKeysAsync</a>(ClaimStripeSandboxKeysRequestBody { ... }) -> WithRawResponseTask&lt;ClaimStripeSandboxKeysResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.ClaimStripeSandboxKeysAsync(
    new ClaimStripeSandboxKeysRequestBody { Token = "token" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ClaimStripeSandboxKeysRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">AssumeStripeInstalledAsync</a>(InstallIntegrationRequestBody { ... }) -> WithRawResponseTask&lt;AssumeStripeInstalledResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.AssumeStripeInstalledAsync(
    new InstallIntegrationRequestBody { Type = IntegrationType.Clerk }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `InstallIntegrationRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">InstallStripeAsync</a>(InstallIntegrationRequestBody { ... }) -> WithRawResponseTask&lt;InstallStripeResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.InstallStripeAsync(
    new InstallIntegrationRequestBody { Type = IntegrationType.Clerk }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `InstallIntegrationRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">InstallStripeClaimableSandboxAsync</a>(InstallStripeSandboxRequestBody { ... }) -> WithRawResponseTask&lt;InstallStripeClaimableSandboxResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.InstallStripeClaimableSandboxAsync(
    new InstallStripeSandboxRequestBody { Email = "email" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `InstallStripeSandboxRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">ListStripeSandboxCountriesAsync</a>() -> WithRawResponseTask&lt;ListStripeSandboxCountriesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.ListStripeSandboxCountriesAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">UninstallIntegrationAsync</a>(integrationId) -> WithRawResponseTask&lt;UninstallIntegrationResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.UninstallIntegrationAsync("integration_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**integrationId:** `string` — integration_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">GetZuoraCalloutSigningSecretAsync</a>() -> WithRawResponseTask&lt;GetZuoraCalloutSigningSecretResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.GetZuoraCalloutSigningSecretAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">DeleteZuoraCalloutAsync</a>(event_) -> WithRawResponseTask&lt;DeleteZuoraCalloutResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.DeleteZuoraCalloutAsync("event");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**event_:** `string` — event
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">RetryZuoraCalloutSetupAsync</a>(RetryZuoraCalloutSetupRequestBody { ... }) -> WithRawResponseTask&lt;RetryZuoraCalloutSetupResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.RetryZuoraCalloutSetupAsync(new RetryZuoraCalloutSetupRequestBody());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RetryZuoraCalloutSetupRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">ListZuoraCreditBundleMappingsAsync</a>(ListZuoraCreditBundleMappingsRequest { ... }) -> WithRawResponseTask&lt;ListZuoraCreditBundleMappingsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.ListZuoraCreditBundleMappingsAsync(
    new ListZuoraCreditBundleMappingsRequest { Limit = 1000000, Offset = 1000000 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListZuoraCreditBundleMappingsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">UpsertZuoraCreditBundleMappingAsync</a>(UpsertZuoraCreditBundleMappingRequestBody { ... }) -> WithRawResponseTask&lt;UpsertZuoraCreditBundleMappingResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.UpsertZuoraCreditBundleMappingAsync(
    new UpsertZuoraCreditBundleMappingRequestBody
    {
        CreditBundleId = "credit_bundle_id",
        RatePlanId = "rate_plan_id",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpsertZuoraCreditBundleMappingRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">DeleteZuoraCreditBundleMappingAsync</a>(mappingId) -> WithRawResponseTask&lt;DeleteZuoraCreditBundleMappingResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.DeleteZuoraCreditBundleMappingAsync("mapping_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**mappingId:** `string` — mapping_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">GetZuoraConnectionHealthAsync</a>() -> WithRawResponseTask&lt;GetZuoraConnectionHealthResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.GetZuoraConnectionHealthAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Integrationsapi.<a href="/src/SchematicHQ.Client/Integrationsapi/IntegrationsapiClient.cs">GetZuoraNotificationsAsync</a>() -> WithRawResponseTask&lt;GetZuoraNotificationsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Integrationsapi.GetZuoraNotificationsAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## licenses
<details><summary><code>client.Licenses.<a href="/src/SchematicHQ.Client/Licenses/LicensesClient.cs">ListLicensesAsync</a>(ListLicensesRequest { ... }) -> WithRawResponseTask&lt;ListLicensesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Licenses.ListLicensesAsync(
    new ListLicensesRequest
    {
        FeatureIds = new List<string>() { "feature_ids" },
        Ids = new List<string>() { "ids" },
        Name = "name",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListLicensesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Licenses.<a href="/src/SchematicHQ.Client/Licenses/LicensesClient.cs">GetSingleLicenseAsync</a>(licenseId) -> WithRawResponseTask&lt;GetSingleLicenseResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Licenses.GetSingleLicenseAsync("license_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**licenseId:** `string` — license_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Licenses.<a href="/src/SchematicHQ.Client/Licenses/LicensesClient.cs">CountLicensesAsync</a>(CountLicensesRequest { ... }) -> WithRawResponseTask&lt;CountLicensesResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Licenses.CountLicensesAsync(
    new CountLicensesRequest
    {
        FeatureIds = new List<string>() { "feature_ids" },
        Ids = new List<string>() { "ids" },
        Name = "name",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountLicensesRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## plangroups
<details><summary><code>client.Plangroups.<a href="/src/SchematicHQ.Client/Plangroups/PlangroupsClient.cs">GetPlanGroupAsync</a>(GetPlanGroupRequest { ... }) -> WithRawResponseTask&lt;GetPlanGroupResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plangroups.GetPlanGroupAsync(new GetPlanGroupRequest { IncludeCompanyCounts = true });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetPlanGroupRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plangroups.<a href="/src/SchematicHQ.Client/Plangroups/PlangroupsClient.cs">CreatePlanGroupAsync</a>(CreatePlanGroupRequestBody { ... }) -> WithRawResponseTask&lt;CreatePlanGroupResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plangroups.CreatePlanGroupAsync(
    new CreatePlanGroupRequestBody
    {
        AddOnIds = new List<string>() { "add_on_ids" },
        CheckoutCollectAddress = true,
        CheckoutCollectEmail = true,
        CheckoutCollectPhone = true,
        CheckoutCollectTaxId = true,
        EnableTaxCollection = true,
        OptInEnabled = true,
        OrderedAddOns = new List<OrderedPlansInGroup>()
        {
            new OrderedPlansInGroup { PlanId = "plan_id" },
        },
        OrderedBundleList = new List<PlanGroupBundleOrder>()
        {
            new PlanGroupBundleOrder { BundleId = "bundleId" },
        },
        OrderedPlans = new List<OrderedPlansInGroup>()
        {
            new OrderedPlansInGroup { PlanId = "plan_id" },
        },
        PreventDowngradesWhenOverLimit = true,
        PreventSelfServiceDowngrade = true,
        ProrationBehavior = ProrationBehavior.CreateProrations,
        ShowAsMonthlyPrices = true,
        ShowCredits = true,
        ShowEstimatedTotal = true,
        ShowFeatureDescription = true,
        ShowHardLimit = true,
        ShowPeriodToggle = true,
        ShowZeroPriceAsFree = true,
        SyncCustomerBillingDetails = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreatePlanGroupRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Plangroups.<a href="/src/SchematicHQ.Client/Plangroups/PlangroupsClient.cs">UpdatePlanGroupAsync</a>(planGroupId, UpdatePlanGroupRequestBody { ... }) -> WithRawResponseTask&lt;UpdatePlanGroupResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Plangroups.UpdatePlanGroupAsync(
    "plan_group_id",
    new UpdatePlanGroupRequestBody
    {
        AddOnIds = new List<string>() { "add_on_ids" },
        CheckoutCollectAddress = true,
        CheckoutCollectEmail = true,
        CheckoutCollectPhone = true,
        CheckoutCollectTaxId = true,
        EnableTaxCollection = true,
        OptInEnabled = true,
        OrderedAddOns = new List<OrderedPlansInGroup>()
        {
            new OrderedPlansInGroup { PlanId = "plan_id" },
        },
        OrderedBundleList = new List<PlanGroupBundleOrder>()
        {
            new PlanGroupBundleOrder { BundleId = "bundleId" },
        },
        OrderedPlans = new List<OrderedPlansInGroup>()
        {
            new OrderedPlansInGroup { PlanId = "plan_id" },
        },
        PreventDowngradesWhenOverLimit = true,
        PreventSelfServiceDowngrade = true,
        ProrationBehavior = ProrationBehavior.CreateProrations,
        ShowAsMonthlyPrices = true,
        ShowCredits = true,
        ShowEstimatedTotal = true,
        ShowFeatureDescription = true,
        ShowHardLimit = true,
        ShowPeriodToggle = true,
        ShowZeroPriceAsFree = true,
        SyncCustomerBillingDetails = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planGroupId:** `string` — plan_group_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdatePlanGroupRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## planmigrations
<details><summary><code>client.Planmigrations.<a href="/src/SchematicHQ.Client/Planmigrations/PlanmigrationsClient.cs">ListCompanyMigrationsAsync</a>(ListCompanyMigrationsRequest { ... }) -> WithRawResponseTask&lt;ListCompanyMigrationsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planmigrations.ListCompanyMigrationsAsync(
    new ListCompanyMigrationsRequest
    {
        MigrationId = "migration_id",
        Q = "q",
        Status = PlanVersionCompanyMigrationStatus.Cancelled,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCompanyMigrationsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Planmigrations.<a href="/src/SchematicHQ.Client/Planmigrations/PlanmigrationsClient.cs">RetryCompanyMigrationAsync</a>(planVersionCompanyMigrationId) -> WithRawResponseTask&lt;RetryCompanyMigrationResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planmigrations.RetryCompanyMigrationAsync("plan_version_company_migration_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planVersionCompanyMigrationId:** `string` — plan_version_company_migration_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Planmigrations.<a href="/src/SchematicHQ.Client/Planmigrations/PlanmigrationsClient.cs">CountCompanyMigrationsAsync</a>(CountCompanyMigrationsRequest { ... }) -> WithRawResponseTask&lt;CountCompanyMigrationsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planmigrations.CountCompanyMigrationsAsync(
    new CountCompanyMigrationsRequest
    {
        MigrationId = "migration_id",
        Q = "q",
        Status = PlanVersionCompanyMigrationStatus.Cancelled,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountCompanyMigrationsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Planmigrations.<a href="/src/SchematicHQ.Client/Planmigrations/PlanmigrationsClient.cs">ListMigrationsAsync</a>(ListMigrationsRequest { ... }) -> WithRawResponseTask&lt;ListMigrationsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planmigrations.ListMigrationsAsync(
    new ListMigrationsRequest
    {
        FeatureId = "feature_id",
        FeaturePlanRolloutId = "feature_plan_rollout_id",
        PlanVersionId = "plan_version_id",
        Status = PlanVersionMigrationStatus.Cancelled,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListMigrationsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Planmigrations.<a href="/src/SchematicHQ.Client/Planmigrations/PlanmigrationsClient.cs">CreateMigrationAsync</a>(CreateMigrationInput { ... }) -> WithRawResponseTask&lt;CreateMigrationResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planmigrations.CreateMigrationAsync(
    new CreateMigrationInput
    {
        PlanId = "plan_id",
        PlanVersionIdTo = "plan_version_id_to",
        Strategy = PlanVersionMigrationStrategy.EndOfBillingPeriod,
        TargetPlanType = PlanType.Plan,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateMigrationInput` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Planmigrations.<a href="/src/SchematicHQ.Client/Planmigrations/PlanmigrationsClient.cs">GetMigrationAsync</a>(planVersionMigrationId) -> WithRawResponseTask&lt;GetMigrationResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planmigrations.GetMigrationAsync("plan_version_migration_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planVersionMigrationId:** `string` — plan_version_migration_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Planmigrations.<a href="/src/SchematicHQ.Client/Planmigrations/PlanmigrationsClient.cs">CancelMigrationAsync</a>(planVersionMigrationId) -> WithRawResponseTask&lt;CancelMigrationResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planmigrations.CancelMigrationAsync("plan_version_migration_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planVersionMigrationId:** `string` — plan_version_migration_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Planmigrations.<a href="/src/SchematicHQ.Client/Planmigrations/PlanmigrationsClient.cs">CompleteMigrationNowAsync</a>(planVersionMigrationId, CompleteMigrationNowRequestBody { ... }) -> WithRawResponseTask&lt;CompleteMigrationNowResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planmigrations.CompleteMigrationNowAsync(
    "plan_version_migration_id",
    new CompleteMigrationNowRequestBody()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planVersionMigrationId:** `string` — plan_version_migration_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `CompleteMigrationNowRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Planmigrations.<a href="/src/SchematicHQ.Client/Planmigrations/PlanmigrationsClient.cs">ReopenNextTermAsync</a>(planVersionMigrationId) -> WithRawResponseTask&lt;ReopenNextTermResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planmigrations.ReopenNextTermAsync("plan_version_migration_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planVersionMigrationId:** `string` — plan_version_migration_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Planmigrations.<a href="/src/SchematicHQ.Client/Planmigrations/PlanmigrationsClient.cs">RetryMigrationAsync</a>(planVersionMigrationId, RetryMigrationRequestBody { ... }) -> WithRawResponseTask&lt;RetryMigrationResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planmigrations.RetryMigrationAsync(
    "plan_version_migration_id",
    new RetryMigrationRequestBody
    {
        ErrorCodes = new List<MigrationErrorCode>()
        {
            MigrationErrorCode.AmbiguousSubscriptionItem,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planVersionMigrationId:** `string` — plan_version_migration_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `RetryMigrationRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Planmigrations.<a href="/src/SchematicHQ.Client/Planmigrations/PlanmigrationsClient.cs">RetryNextTermAsync</a>(planVersionMigrationId) -> WithRawResponseTask&lt;RetryNextTermResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planmigrations.RetryNextTermAsync("plan_version_migration_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**planVersionMigrationId:** `string` — plan_version_migration_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Planmigrations.<a href="/src/SchematicHQ.Client/Planmigrations/PlanmigrationsClient.cs">CountMigrationsAsync</a>(CountMigrationsRequest { ... }) -> WithRawResponseTask&lt;CountMigrationsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planmigrations.CountMigrationsAsync(
    new CountMigrationsRequest
    {
        FeatureId = "feature_id",
        FeaturePlanRolloutId = "feature_plan_rollout_id",
        PlanVersionId = "plan_version_id",
        Status = PlanVersionMigrationStatus.Cancelled,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountMigrationsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Planmigrations.<a href="/src/SchematicHQ.Client/Planmigrations/PlanmigrationsClient.cs">PreviewMigrationAsync</a>(PreviewMigrationRequestBody { ... }) -> WithRawResponseTask&lt;PreviewMigrationResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Planmigrations.PreviewMigrationAsync(
    new PreviewMigrationRequestBody
    {
        PlanId = "plan_id",
        PlanVersionIdTo = "plan_version_id_to",
        TargetPlanType = PlanType.Plan,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PreviewMigrationRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## componentspublic
<details><summary><code>client.Componentspublic.<a href="/src/SchematicHQ.Client/Componentspublic/ComponentspublicClient.cs">GetPublicPlansAsync</a>() -> WithRawResponseTask&lt;GetPublicPlansResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Componentspublic.GetPublicPlansAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## scheduledcheckout
<details><summary><code>client.Scheduledcheckout.<a href="/src/SchematicHQ.Client/Scheduledcheckout/ScheduledcheckoutClient.cs">ListScheduledCheckoutsAsync</a>(ListScheduledCheckoutsRequest { ... }) -> WithRawResponseTask&lt;ListScheduledCheckoutsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Scheduledcheckout.ListScheduledCheckoutsAsync(
    new ListScheduledCheckoutsRequest
    {
        CompanyId = "company_id",
        Status = ScheduledCheckoutStatus.Cancelled,
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListScheduledCheckoutsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Scheduledcheckout.<a href="/src/SchematicHQ.Client/Scheduledcheckout/ScheduledcheckoutClient.cs">CreateScheduledCheckoutAsync</a>(CreateScheduledCheckoutRequest { ... }) -> WithRawResponseTask&lt;CreateScheduledCheckoutResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Scheduledcheckout.CreateScheduledCheckoutAsync(
    new CreateScheduledCheckoutRequest
    {
        CompanyId = "company_id",
        ExecuteAfter = new DateTime(2024, 01, 15, 09, 30, 00, 000),
        FromPlanId = "from_plan_id",
        ToPlanId = "to_plan_id",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateScheduledCheckoutRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Scheduledcheckout.<a href="/src/SchematicHQ.Client/Scheduledcheckout/ScheduledcheckoutClient.cs">GetScheduledCheckoutAsync</a>(scheduledCheckoutId) -> WithRawResponseTask&lt;GetScheduledCheckoutResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Scheduledcheckout.GetScheduledCheckoutAsync("scheduled_checkout_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**scheduledCheckoutId:** `string` — scheduled_checkout_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Scheduledcheckout.<a href="/src/SchematicHQ.Client/Scheduledcheckout/ScheduledcheckoutClient.cs">UpdateScheduledCheckoutAsync</a>(scheduledCheckoutId, UpdateScheduledCheckoutRequest { ... }) -> WithRawResponseTask&lt;UpdateScheduledCheckoutResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Scheduledcheckout.UpdateScheduledCheckoutAsync(
    "scheduled_checkout_id",
    new UpdateScheduledCheckoutRequest()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**scheduledCheckoutId:** `string` — scheduled_checkout_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateScheduledCheckoutRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## accesstokens
<details><summary><code>client.Accesstokens.<a href="/src/SchematicHQ.Client/Accesstokens/AccesstokensClient.cs">IssueTemporaryAccessTokenAsync</a>(IssueTemporaryAccessTokenRequestBody { ... }) -> WithRawResponseTask&lt;IssueTemporaryAccessTokenResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Accesstokens.IssueTemporaryAccessTokenAsync(
    new IssueTemporaryAccessTokenRequestBody
    {
        Lookup = new Dictionary<string, string>() { { "key", "value" } },
        ResourceType = "company",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `IssueTemporaryAccessTokenRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## webhooks
<details><summary><code>client.Webhooks.<a href="/src/SchematicHQ.Client/Webhooks/WebhooksClient.cs">ListWebhookEventsAsync</a>(ListWebhookEventsRequest { ... }) -> WithRawResponseTask&lt;ListWebhookEventsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.ListWebhookEventsAsync(
    new ListWebhookEventsRequest
    {
        Ids = new List<string>() { "ids" },
        Q = "q",
        WebhookId = "webhook_id",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListWebhookEventsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Webhooks.<a href="/src/SchematicHQ.Client/Webhooks/WebhooksClient.cs">GetWebhookEventAsync</a>(webhookEventId) -> WithRawResponseTask&lt;GetWebhookEventResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.GetWebhookEventAsync("webhook_event_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**webhookEventId:** `string` — webhook_event_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Webhooks.<a href="/src/SchematicHQ.Client/Webhooks/WebhooksClient.cs">CountWebhookEventsAsync</a>(CountWebhookEventsRequest { ... }) -> WithRawResponseTask&lt;CountWebhookEventsResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.CountWebhookEventsAsync(
    new CountWebhookEventsRequest
    {
        Ids = new List<string>() { "ids" },
        Q = "q",
        WebhookId = "webhook_id",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountWebhookEventsRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Webhooks.<a href="/src/SchematicHQ.Client/Webhooks/WebhooksClient.cs">ListWebhooksAsync</a>(ListWebhooksRequest { ... }) -> WithRawResponseTask&lt;ListWebhooksResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.ListWebhooksAsync(
    new ListWebhooksRequest
    {
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListWebhooksRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Webhooks.<a href="/src/SchematicHQ.Client/Webhooks/WebhooksClient.cs">CreateWebhookAsync</a>(CreateWebhookRequestBody { ... }) -> WithRawResponseTask&lt;CreateWebhookResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.CreateWebhookAsync(
    new CreateWebhookRequestBody
    {
        Name = "name",
        RequestTypes = new List<WebhookRequestType>() { WebhookRequestType.SubscriptionTrialEnded },
        Url = "url",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateWebhookRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Webhooks.<a href="/src/SchematicHQ.Client/Webhooks/WebhooksClient.cs">GetWebhookAsync</a>(webhookId) -> WithRawResponseTask&lt;GetWebhookResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.GetWebhookAsync("webhook_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**webhookId:** `string` — webhook_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Webhooks.<a href="/src/SchematicHQ.Client/Webhooks/WebhooksClient.cs">UpdateWebhookAsync</a>(webhookId, UpdateWebhookRequestBody { ... }) -> WithRawResponseTask&lt;UpdateWebhookResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.UpdateWebhookAsync("webhook_id", new UpdateWebhookRequestBody());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**webhookId:** `string` — webhook_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateWebhookRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Webhooks.<a href="/src/SchematicHQ.Client/Webhooks/WebhooksClient.cs">DeleteWebhookAsync</a>(webhookId) -> WithRawResponseTask&lt;DeleteWebhookResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.DeleteWebhookAsync("webhook_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**webhookId:** `string` — webhook_id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Webhooks.<a href="/src/SchematicHQ.Client/Webhooks/WebhooksClient.cs">SendTestWebhookActionAsync</a>(webhookId, TestWebhookRequestBody { ... }) -> WithRawResponseTask&lt;SendTestWebhookActionResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.SendTestWebhookActionAsync(
    "webhook_id",
    new TestWebhookRequestBody { RequestType = WebhookRequestType.SubscriptionTrialEnded }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**webhookId:** `string` — webhook_id
    
</dd>
</dl>

<dl>
<dd>

**request:** `TestWebhookRequestBody` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Webhooks.<a href="/src/SchematicHQ.Client/Webhooks/WebhooksClient.cs">CountWebhooksAsync</a>(CountWebhooksRequest { ... }) -> WithRawResponseTask&lt;CountWebhooksResponse&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Webhooks.CountWebhooksAsync(
    new CountWebhooksRequest
    {
        Q = "q",
        Limit = 1000000,
        Offset = 1000000,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CountWebhooksRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

