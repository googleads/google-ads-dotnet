// Copyright 2026 Google LLC
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     https://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using CommandLine;
using Google.Ads.Gax.Examples;
using Google.Ads.Gax.Util;
using Google.Ads.GoogleAds.Lib;
using Google.Ads.GoogleAds.V26.Common;
using Google.Ads.GoogleAds.V26.Errors;
using Google.Ads.GoogleAds.V26.Resources;
using Google.Ads.GoogleAds.V26.Services;
using System;
using static Google.Ads.GoogleAds.V26.Common.CampaignGoalSettings.Types;
using static Google.Ads.GoogleAds.V26.Common.GoalSetting.Types;
using static Google.Ads.GoogleAds.V26.Enums.CustomerLifecycleOptimizationModeEnum.Types;

namespace Google.Ads.GoogleAds.Examples.V26
{
    /// <summary>
    /// This example configures account-level customer lifecycle goals (New Customer Acquisition,
    /// Customer Retention, and Loyalty Retention) using GoalService and attaches campaign-level
    /// configurations using CampaignGoalConfigService.
    ///
    /// <para>Prerequisites: An account can have at most one Goal per lifecycle goal type, and
    /// GoalService does not support removing goals. Re-running creation on an account that already
    /// has a goal of that type fails with GoalError.*_GOAL_ALREADY_EXISTS; query existing goals
    /// with GoogleAdsService and update them instead. Pass a Performance Max or Shopping campaign
    /// ID when enabling --configureRetentionGoal or --configureLoyaltyGoal (loyalty member
    /// benefits in PLAs are not supported on Search campaigns, and Customer Retention requires
    /// Customer Match user list eligibility).</para>
    ///
    /// <para>Note: If your account uses cross-account conversion tracking, configure account-level
    /// Goal resources in the conversion manager account while keeping CampaignGoalConfig resources
    /// in the client advertising account. This example uses a single --customerId for both
    /// services.</para>
    /// </summary>
    public class ConfigureCustomerLifecycleGoals : ExampleBase
    {
        /// <summary>
        /// Command line options for running the <see cref="ConfigureCustomerLifecycleGoals"/>
        /// example.
        /// </summary>
        public class Options : OptionsBase
        {
            /// <summary>
            /// The Google Ads customer ID.
            /// </summary>
            [Option("customerId", Required = true, HelpText = "The Google Ads customer ID.")]
            public long CustomerId { get; set; }

            /// <summary>
            /// The ID of a supported campaign to attach the lifecycle goal configuration to.
            /// </summary>
            [Option("campaignId", Required = true, HelpText =
                "The ID of a supported campaign (for example, Performance Max or Shopping) to " +
                "attach the lifecycle goal configuration to.")]
            public long CampaignId { get; set; }

            /// <summary>
            /// Whether to also configure a Customer Retention goal and campaign config.
            /// </summary>
            [Option("configureRetentionGoal", Required = false, HelpText =
                "Switch flag (pass without a value) to also configure a Customer Retention goal " +
                "and campaign config.")]
            public bool ConfigureRetentionGoal { get; set; } = false;

            /// <summary>
            /// Whether to also configure a Loyalty Retention goal and campaign config.
            /// </summary>
            [Option("configureLoyaltyGoal", Required = false, HelpText =
                "Switch flag (pass without a value) to also configure a Loyalty Retention goal " +
                "and campaign config (requires a Performance Max or Shopping campaign for PLA " +
                "benefits).")]
            public bool ConfigureLoyaltyGoal { get; set; } = false;
        }

        /// <summary>
        /// Main method, to run this code example as a standalone application.
        /// </summary>
        /// <param name="args">The command line arguments.</param>
        public static void Main(string[] args)
        {
            Options options = ExampleUtilities.ParseCommandLine<Options>(args);

            ConfigureCustomerLifecycleGoals codeExample = new ConfigureCustomerLifecycleGoals();
            Console.WriteLine(codeExample.Description);
            codeExample.Run(
                new GoogleAdsClient(),
                options.CustomerId,
                options.CampaignId,
                options.ConfigureRetentionGoal,
                options.ConfigureLoyaltyGoal);
        }

        /// <summary>
        /// Returns a description about the code example.
        /// </summary>
        public override string Description =>
            "This example configures account-level customer lifecycle goals (New Customer " +
            "Acquisition, Customer Retention, and Loyalty Retention) using GoalService and " +
            "attaches campaign-level configurations using CampaignGoalConfigService. Note: Each " +
            "account allows at most one Goal per lifecycle type (re-running creation fails with " +
            "*_GOAL_ALREADY_EXISTS). Use a Performance Max or Shopping campaign when enabling " +
            "retention or loyalty configs, and configure account-level Goal resources in the " +
            "conversion manager account if using cross-account conversion tracking.";

        /// <summary>
        /// Runs the code example.
        /// </summary>
        /// <param name="client">The Google Ads client.</param>
        /// <param name="customerId">The Google Ads customer ID.</param>
        /// <param name="campaignId">The campaign ID to attach the lifecycle goal configuration
        /// to.</param>
        /// <param name="configureRetentionGoal">Whether to also configure a Customer Retention
        /// goal and campaign config.</param>
        /// <param name="configureLoyaltyGoal">Whether to also configure a Loyalty Retention
        /// goal and campaign config.</param>
        public void Run(
            GoogleAdsClient client,
            long customerId,
            long campaignId,
            bool configureRetentionGoal = false,
            bool configureLoyaltyGoal = false)
        {
            string campaignResourceName = ResourceNames.Campaign(customerId, campaignId);

            try
            {
                // Note: Each helper below retrieves its service client and sends a single
                // operation so the [START]/[END] snippets remain self-contained. In production
                // code, reuse GoalServiceClient and CampaignGoalConfigServiceClient instances
                // across calls and batch independent operations into a single mutate request.
                string ncaGoalResourceName = CreateNcaGoal(client, customerId);
                UpdateNcaGoal(client, customerId, ncaGoalResourceName);
                CreateCampaignNcaConfig(
                    client, customerId, ncaGoalResourceName, campaignResourceName);

                if (configureRetentionGoal)
                {
                    string retentionGoalResourceName = CreateRetentionGoal(client, customerId);
                    CreateCampaignRetentionConfig(
                        client, customerId, retentionGoalResourceName, campaignResourceName);
                }

                if (configureLoyaltyGoal)
                {
                    string loyaltyGoalResourceName =
                        CreateLoyaltyRetentionGoal(client, customerId);
                    CreateCampaignLoyaltyRetentionConfig(
                        client, customerId, loyaltyGoalResourceName, campaignResourceName);
                }
            }
            catch (GoogleAdsException e)
            {
                Console.WriteLine("Failure:");
                Console.WriteLine($"Message: {e.Message}");
                Console.WriteLine($"Failure: {e.Failure}");
                Console.WriteLine($"Request ID: {e.RequestId}");
                throw;
            }
        }

        /// <summary>
        /// Creates an account-level New Customer Acquisition (NCA) goal.
        /// </summary>
        /// <param name="client">The Google Ads client.</param>
        /// <param name="customerId">The Google Ads customer ID.</param>
        /// <returns>The resource name of the created Goal.</returns>
        // [START create_nca_goal]
        private static string CreateNcaGoal(GoogleAdsClient client, long customerId)
        {
            GoalServiceClient goalService = client.GetService(Services.V26.GoalService);

            // Do not set GoalType; it is output-only and inferred from
            // NewCustomerAcquisitionGoalSettings.
            Goal goal = new Goal
            {
                NewCustomerAcquisitionGoalSettings = new NewCustomerAcquisitionGoal
                {
                    ValueSettings = new CustomerLifecycleOptimizationValueSettings
                    {
                        AdditionalValue = 50.0,
                        // High lifetime value must be greater than AdditionalValue.
                        AdditionalHighLifetimeValue = 100.0
                    }
                }
            };

            GoalOperation operation = new GoalOperation { Create = goal };
            MutateGoalsResponse response = goalService.MutateGoals(
                customerId.ToString(), new[] { operation });

            string resourceName = response.Results[0].ResourceName;
            Console.WriteLine($"Created New Customer Acquisition goal: '{resourceName}'.");
            return resourceName;
        }
        // [END create_nca_goal]

        /// <summary>
        /// Updates value settings on an existing New Customer Acquisition goal.
        /// </summary>
        /// <param name="client">The Google Ads client.</param>
        /// <param name="customerId">The Google Ads customer ID.</param>
        /// <param name="goalResourceName">The resource name of the existing NCA Goal.</param>
        // [START update_nca_goal]
        private static void UpdateNcaGoal(
            GoogleAdsClient client, long customerId, string goalResourceName)
        {
            GoalServiceClient goalService = client.GetService(Services.V26.GoalService);

            Goal goal = new Goal
            {
                ResourceName = goalResourceName,
                NewCustomerAcquisitionGoalSettings = new NewCustomerAcquisitionGoal
                {
                    ValueSettings = new CustomerLifecycleOptimizationValueSettings
                    {
                        AdditionalValue = 55.0,
                        AdditionalHighLifetimeValue = 110.0
                    }
                }
            };

            GoalOperation operation = new GoalOperation
            {
                Update = goal,
                UpdateMask = FieldMasks.AllSetFieldsOf(goal)
            };

            MutateGoalsResponse response = goalService.MutateGoals(
                customerId.ToString(), new[] { operation });
            Console.WriteLine(
                $"Updated New Customer Acquisition goal: '{response.Results[0].ResourceName}'.");
        }
        // [END update_nca_goal]

        /// <summary>
        /// Creates an account-level Customer Retention goal.
        /// </summary>
        /// <param name="client">The Google Ads client.</param>
        /// <param name="customerId">The Google Ads customer ID.</param>
        /// <returns>The resource name of the created Goal.</returns>
        // [START create_retention_goal]
        private static string CreateRetentionGoal(GoogleAdsClient client, long customerId)
        {
            GoalServiceClient goalService = client.GetService(Services.V26.GoalService);

            // Do not set GoalType; it is output-only and inferred from RetentionGoalSettings.
            Goal goal = new Goal
            {
                RetentionGoalSettings = new RetentionGoal
                {
                    ValueSettings = new CustomerLifecycleOptimizationValueSettings
                    {
                        AdditionalValue = 50.0,
                        // High lifetime value must be greater than AdditionalValue.
                        AdditionalHighLifetimeValue = 100.0
                    }
                }
            };

            GoalOperation operation = new GoalOperation { Create = goal };
            MutateGoalsResponse response = goalService.MutateGoals(
                customerId.ToString(), new[] { operation });

            string resourceName = response.Results[0].ResourceName;
            Console.WriteLine($"Created Customer Retention goal: '{resourceName}'.");
            return resourceName;
        }
        // [END create_retention_goal]

        /// <summary>
        /// Creates an account-level Loyalty Retention goal.
        /// </summary>
        /// <param name="client">The Google Ads client.</param>
        /// <param name="customerId">The Google Ads customer ID.</param>
        /// <returns>The resource name of the created Goal.</returns>
        // [START create_loyalty_retention_goal]
        private static string CreateLoyaltyRetentionGoal(GoogleAdsClient client, long customerId)
        {
            GoalServiceClient goalService = client.GetService(Services.V26.GoalService);

            // Do not set GoalType; it is output-only and inferred from
            // LoyaltyRetentionGoalSettings.
            Goal goal = new Goal
            {
                LoyaltyRetentionGoalSettings = new LoyaltyRetentionGoal
                {
                    ValueSettings = new CustomerLifecycleOptimizationValueSettings
                    {
                        ValueMultiplier = 1.5
                    }
                }
            };

            GoalOperation operation = new GoalOperation { Create = goal };
            MutateGoalsResponse response = goalService.MutateGoals(
                customerId.ToString(), new[] { operation });

            string resourceName = response.Results[0].ResourceName;
            Console.WriteLine($"Created Loyalty Retention goal: '{resourceName}'.");
            return resourceName;
        }
        // [END create_loyalty_retention_goal]

        /// <summary>
        /// Creates a CampaignGoalConfig for New Customer Acquisition (NCA).
        /// </summary>
        /// <param name="client">The Google Ads client.</param>
        /// <param name="customerId">The Google Ads customer ID.</param>
        /// <param name="goalResourceName">The resource name of an existing NCA Goal.</param>
        /// <param name="campaignResourceName">The resource name of an existing Campaign.</param>
        // [START create_campaign_nca_config]
        private static void CreateCampaignNcaConfig(
            GoogleAdsClient client,
            long customerId,
            string goalResourceName,
            string campaignResourceName)
        {
            CampaignGoalConfigServiceClient campaignGoalConfigService =
                client.GetService(Services.V26.CampaignGoalConfigService);

            CampaignGoalConfig goalConfig = new CampaignGoalConfig
            {
                Campaign = campaignResourceName,
                Goal = goalResourceName,
                CampaignNewCustomerAcquisitionSettings =
                    new CampaignNewCustomerAcquisitionGoalSettings
                    {
                        // Set the target option to target both new and existing customers.
                        TargetOption = CustomerLifecycleOptimizationMode.TargetAll,
                        // Optionally override value settings. Set only AdditionalValue so this
                        // configuration works across all eligible campaign types.
                        ValueSettingsOverride = new CustomerLifecycleOptimizationValueSettings
                        {
                            AdditionalValue = 60.0
                        }
                    }
            };

            CampaignGoalConfigOperation operation = new CampaignGoalConfigOperation
            {
                Create = goalConfig
            };

            MutateCampaignGoalConfigsResponse response =
                campaignGoalConfigService.MutateCampaignGoalConfigs(
                    customerId.ToString(), new[] { operation });
            Console.WriteLine(
                $"Created campaign NCA goal config: '{response.Results[0].ResourceName}'.");
        }
        // [END create_campaign_nca_config]

        /// <summary>
        /// Creates a CampaignGoalConfig for Customer Retention.
        /// </summary>
        /// <param name="client">The Google Ads client.</param>
        /// <param name="customerId">The Google Ads customer ID.</param>
        /// <param name="goalResourceName">The resource name of an existing Retention Goal.</param>
        /// <param name="campaignResourceName">The resource name of an existing Campaign.</param>
        // [START create_campaign_retention_config]
        private static void CreateCampaignRetentionConfig(
            GoogleAdsClient client,
            long customerId,
            string goalResourceName,
            string campaignResourceName)
        {
            CampaignGoalConfigServiceClient campaignGoalConfigService =
                client.GetService(Services.V26.CampaignGoalConfigService);

            CampaignGoalConfig goalConfig = new CampaignGoalConfig
            {
                Campaign = campaignResourceName,
                Goal = goalResourceName,
                CampaignRetentionSettings = new CampaignRetentionGoalSettings
                {
                    // Defaults to TargetAll. Setting TargetSpecific (retention-only mode)
                    // requires allowlist access, disallows value overrides, and cannot be
                    // combined with NCA or Loyalty Retention value configs on the same campaign.
                    TargetOption = CustomerLifecycleOptimizationMode.TargetAll
                }
            };

            CampaignGoalConfigOperation operation = new CampaignGoalConfigOperation
            {
                Create = goalConfig
            };

            MutateCampaignGoalConfigsResponse response =
                campaignGoalConfigService.MutateCampaignGoalConfigs(
                    customerId.ToString(), new[] { operation });
            Console.WriteLine(
                "Created campaign retention goal config: " +
                $"'{response.Results[0].ResourceName}'.");
        }
        // [END create_campaign_retention_config]

        /// <summary>
        /// Creates a CampaignGoalConfig for Loyalty Retention.
        /// </summary>
        /// <param name="client">The Google Ads client.</param>
        /// <param name="customerId">The Google Ads customer ID.</param>
        /// <param name="goalResourceName">The resource name of an existing Loyalty Goal.</param>
        /// <param name="campaignResourceName">The resource name of an existing Campaign.</param>
        // [START create_campaign_loyalty_retention_config]
        private static void CreateCampaignLoyaltyRetentionConfig(
            GoogleAdsClient client,
            long customerId,
            string goalResourceName,
            string campaignResourceName)
        {
            CampaignGoalConfigServiceClient campaignGoalConfigService =
                client.GetService(Services.V26.CampaignGoalConfigService);

            CampaignGoalConfig goalConfig = new CampaignGoalConfig
            {
                Campaign = campaignResourceName,
                Goal = goalResourceName,
                CampaignLoyaltyRetentionSettings = new CampaignLoyaltyRetentionGoalSettings
                {
                    // Enable bid adjustments and targeted loyalty benefits in PLAs.
                    // Note: ShowTargetedLoyaltyMemberBenefitsInPla is supported for Performance
                    // Max and Shopping campaigns, not Search campaigns.
                    EnableBidAdjustmentsForLoyaltyMembers = true,
                    ShowTargetedLoyaltyMemberBenefitsInPla = true
                }
            };

            CampaignGoalConfigOperation operation = new CampaignGoalConfigOperation
            {
                Create = goalConfig
            };

            MutateCampaignGoalConfigsResponse response =
                campaignGoalConfigService.MutateCampaignGoalConfigs(
                    customerId.ToString(), new[] { operation });
            Console.WriteLine(
                "Created campaign loyalty retention goal config: " +
                $"'{response.Results[0].ResourceName}'.");
        }
        // [END create_campaign_loyalty_retention_config]
    }
}
