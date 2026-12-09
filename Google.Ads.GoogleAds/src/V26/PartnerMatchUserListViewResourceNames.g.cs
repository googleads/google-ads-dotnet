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

// Generated code. DO NOT EDIT!

#pragma warning disable CS8981
using gax = Google.Api.Gax;
using sys = System;

namespace Google.Ads.GoogleAds.V26.Resources
{
    /// <summary>Resource name for the <c>PartnerMatchUserListView</c> resource.</summary>
    public sealed partial class PartnerMatchUserListViewName : gax::IResourceName, sys::IEquatable<PartnerMatchUserListViewName>
    {
        /// <summary>The possible contents of <see cref="PartnerMatchUserListViewName"/>.</summary>
        public enum ResourceNameType
        {
            /// <summary>An unparsed resource name.</summary>
            Unparsed = 0,

            /// <summary>
            /// A resource name with pattern
            /// <c>customers/{customer_id}/partnerMatchUserListViews/{user_list_id}~{partner_customer_id}</c>.
            /// </summary>
            CustomerUserListPartnerCustomer = 1,
        }

        private static gax::PathTemplate s_customerUserListPartnerCustomer = new gax::PathTemplate("customers/{customer_id}/partnerMatchUserListViews/{user_list_id_partner_customer_id}");

        /// <summary>
        /// Creates a <see cref="PartnerMatchUserListViewName"/> containing an unparsed resource name.
        /// </summary>
        /// <param name="unparsedResourceName">The unparsed resource name. Must not be <c>null</c>.</param>
        /// <returns>
        /// A new instance of <see cref="PartnerMatchUserListViewName"/> containing the provided
        /// <paramref name="unparsedResourceName"/>.
        /// </returns>
        public static PartnerMatchUserListViewName FromUnparsed(gax::UnparsedResourceName unparsedResourceName) =>
            new PartnerMatchUserListViewName(ResourceNameType.Unparsed, gax::GaxPreconditions.CheckNotNull(unparsedResourceName, nameof(unparsedResourceName)));

        /// <summary>
        /// Creates a <see cref="PartnerMatchUserListViewName"/> with the pattern
        /// <c>customers/{customer_id}/partnerMatchUserListViews/{user_list_id}~{partner_customer_id}</c>.
        /// </summary>
        /// <param name="customerId">The <c>Customer</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="userListId">The <c>UserList</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="partnerCustomerId">The <c>PartnerCustomer</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>
        /// A new instance of <see cref="PartnerMatchUserListViewName"/> constructed from the provided ids.
        /// </returns>
        public static PartnerMatchUserListViewName FromCustomerUserListPartnerCustomer(string customerId, string userListId, string partnerCustomerId) =>
            new PartnerMatchUserListViewName(ResourceNameType.CustomerUserListPartnerCustomer, customerId: gax::GaxPreconditions.CheckNotNullOrEmpty(customerId, nameof(customerId)), userListId: gax::GaxPreconditions.CheckNotNullOrEmpty(userListId, nameof(userListId)), partnerCustomerId: gax::GaxPreconditions.CheckNotNullOrEmpty(partnerCustomerId, nameof(partnerCustomerId)));

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="PartnerMatchUserListViewName"/> with
        /// pattern <c>customers/{customer_id}/partnerMatchUserListViews/{user_list_id}~{partner_customer_id}</c>.
        /// </summary>
        /// <param name="customerId">The <c>Customer</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="userListId">The <c>UserList</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="partnerCustomerId">The <c>PartnerCustomer</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>
        /// The string representation of this <see cref="PartnerMatchUserListViewName"/> with pattern
        /// <c>customers/{customer_id}/partnerMatchUserListViews/{user_list_id}~{partner_customer_id}</c>.
        /// </returns>
        public static string Format(string customerId, string userListId, string partnerCustomerId) =>
            FormatCustomerUserListPartnerCustomer(customerId, userListId, partnerCustomerId);

        /// <summary>
        /// Formats the IDs into the string representation of this <see cref="PartnerMatchUserListViewName"/> with
        /// pattern <c>customers/{customer_id}/partnerMatchUserListViews/{user_list_id}~{partner_customer_id}</c>.
        /// </summary>
        /// <param name="customerId">The <c>Customer</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="userListId">The <c>UserList</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="partnerCustomerId">The <c>PartnerCustomer</c> ID. Must not be <c>null</c> or empty.</param>
        /// <returns>
        /// The string representation of this <see cref="PartnerMatchUserListViewName"/> with pattern
        /// <c>customers/{customer_id}/partnerMatchUserListViews/{user_list_id}~{partner_customer_id}</c>.
        /// </returns>
        public static string FormatCustomerUserListPartnerCustomer(string customerId, string userListId, string partnerCustomerId) =>
            s_customerUserListPartnerCustomer.Expand(gax::GaxPreconditions.CheckNotNullOrEmpty(customerId, nameof(customerId)), $"{(gax::GaxPreconditions.CheckNotNullOrEmpty(userListId, nameof(userListId)))}~{(gax::GaxPreconditions.CheckNotNullOrEmpty(partnerCustomerId, nameof(partnerCustomerId)))}");

        /// <summary>
        /// Parses the given resource name string into a new <see cref="PartnerMatchUserListViewName"/> instance.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description>
        /// <c>customers/{customer_id}/partnerMatchUserListViews/{user_list_id}~{partner_customer_id}</c>
        /// </description>
        /// </item>
        /// </list>
        /// </remarks>
        /// <param name="partnerMatchUserListViewName">
        /// The resource name in string form. Must not be <c>null</c>.
        /// </param>
        /// <returns>The parsed <see cref="PartnerMatchUserListViewName"/> if successful.</returns>
        public static PartnerMatchUserListViewName Parse(string partnerMatchUserListViewName) =>
            Parse(partnerMatchUserListViewName, false);

        /// <summary>
        /// Parses the given resource name string into a new <see cref="PartnerMatchUserListViewName"/> instance;
        /// optionally allowing an unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description>
        /// <c>customers/{customer_id}/partnerMatchUserListViews/{user_list_id}~{partner_customer_id}</c>
        /// </description>
        /// </item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="partnerMatchUserListViewName">
        /// The resource name in string form. Must not be <c>null</c>.
        /// </param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <returns>The parsed <see cref="PartnerMatchUserListViewName"/> if successful.</returns>
        public static PartnerMatchUserListViewName Parse(string partnerMatchUserListViewName, bool allowUnparsed) =>
            TryParse(partnerMatchUserListViewName, allowUnparsed, out PartnerMatchUserListViewName result) ? result : throw new sys::ArgumentException("The given resource-name matches no pattern.");

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="PartnerMatchUserListViewName"/>
        /// instance.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description>
        /// <c>customers/{customer_id}/partnerMatchUserListViews/{user_list_id}~{partner_customer_id}</c>
        /// </description>
        /// </item>
        /// </list>
        /// </remarks>
        /// <param name="partnerMatchUserListViewName">
        /// The resource name in string form. Must not be <c>null</c>.
        /// </param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="PartnerMatchUserListViewName"/>, or <c>null</c> if parsing
        /// failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string partnerMatchUserListViewName, out PartnerMatchUserListViewName result) =>
            TryParse(partnerMatchUserListViewName, false, out result);

        /// <summary>
        /// Tries to parse the given resource name string into a new <see cref="PartnerMatchUserListViewName"/>
        /// instance; optionally allowing an unparseable resource name.
        /// </summary>
        /// <remarks>
        /// To parse successfully, the resource name must be formatted as one of the following:
        /// <list type="bullet">
        /// <item>
        /// <description>
        /// <c>customers/{customer_id}/partnerMatchUserListViews/{user_list_id}~{partner_customer_id}</c>
        /// </description>
        /// </item>
        /// </list>
        /// Or may be in any format if <paramref name="allowUnparsed"/> is <c>true</c>.
        /// </remarks>
        /// <param name="partnerMatchUserListViewName">
        /// The resource name in string form. Must not be <c>null</c>.
        /// </param>
        /// <param name="allowUnparsed">
        /// If <c>true</c> will successfully store an unparseable resource name into the <see cref="UnparsedResource"/>
        /// property; otherwise will throw an <see cref="sys::ArgumentException"/> if an unparseable resource name is
        /// specified.
        /// </param>
        /// <param name="result">
        /// When this method returns, the parsed <see cref="PartnerMatchUserListViewName"/>, or <c>null</c> if parsing
        /// failed.
        /// </param>
        /// <returns><c>true</c> if the name was parsed successfully; <c>false</c> otherwise.</returns>
        public static bool TryParse(string partnerMatchUserListViewName, bool allowUnparsed, out PartnerMatchUserListViewName result)
        {
            gax::GaxPreconditions.CheckNotNull(partnerMatchUserListViewName, nameof(partnerMatchUserListViewName));
            gax::TemplatedResourceName resourceName;
            if (s_customerUserListPartnerCustomer.TryParseName(partnerMatchUserListViewName, out resourceName))
            {
                string[] split1 = ParseSplitHelper(resourceName[1], new char[] { '~', });
                if (split1 == null)
                {
                    result = null;
                    return false;
                }
                result = FromCustomerUserListPartnerCustomer(resourceName[0], split1[0], split1[1]);
                return true;
            }
            if (allowUnparsed)
            {
                if (gax::UnparsedResourceName.TryParse(partnerMatchUserListViewName, out gax::UnparsedResourceName unparsedResourceName))
                {
                    result = FromUnparsed(unparsedResourceName);
                    return true;
                }
            }
            result = null;
            return false;
        }

        private static string[] ParseSplitHelper(string s, char[] separators)
        {
            string[] result = new string[separators.Length + 1];
            int i0 = 0;
            for (int i = 0; i <= separators.Length; i++)
            {
                int i1 = i < separators.Length ? s.IndexOf(separators[i], i0) : s.Length;
                if (i1 < 0 || i1 == i0)
                {
                    return null;
                }
                result[i] = s.Substring(i0, i1 - i0);
                i0 = i1 + 1;
            }
            return result;
        }

        private PartnerMatchUserListViewName(ResourceNameType type, gax::UnparsedResourceName unparsedResourceName = null, string customerId = null, string partnerCustomerId = null, string userListId = null)
        {
            Type = type;
            UnparsedResource = unparsedResourceName;
            CustomerId = customerId;
            PartnerCustomerId = partnerCustomerId;
            UserListId = userListId;
        }

        /// <summary>
        /// Constructs a new instance of a <see cref="PartnerMatchUserListViewName"/> class from the component parts of
        /// pattern <c>customers/{customer_id}/partnerMatchUserListViews/{user_list_id}~{partner_customer_id}</c>
        /// </summary>
        /// <param name="customerId">The <c>Customer</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="userListId">The <c>UserList</c> ID. Must not be <c>null</c> or empty.</param>
        /// <param name="partnerCustomerId">The <c>PartnerCustomer</c> ID. Must not be <c>null</c> or empty.</param>
        public PartnerMatchUserListViewName(string customerId, string userListId, string partnerCustomerId) : this(ResourceNameType.CustomerUserListPartnerCustomer, customerId: gax::GaxPreconditions.CheckNotNullOrEmpty(customerId, nameof(customerId)), userListId: gax::GaxPreconditions.CheckNotNullOrEmpty(userListId, nameof(userListId)), partnerCustomerId: gax::GaxPreconditions.CheckNotNullOrEmpty(partnerCustomerId, nameof(partnerCustomerId)))
        {
        }

        /// <summary>The <see cref="ResourceNameType"/> of the contained resource name.</summary>
        public ResourceNameType Type { get; }

        /// <summary>
        /// The contained <see cref="gax::UnparsedResourceName"/>. Only non-<c>null</c> if this instance contains an
        /// unparsed resource name.
        /// </summary>
        public gax::UnparsedResourceName UnparsedResource { get; }

        /// <summary>
        /// The <c>Customer</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource name.
        /// </summary>
        public string CustomerId { get; }

        /// <summary>
        /// The <c>PartnerCustomer</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource
        /// name.
        /// </summary>
        public string PartnerCustomerId { get; }

        /// <summary>
        /// The <c>UserList</c> ID. Will not be <c>null</c>, unless this instance contains an unparsed resource name.
        /// </summary>
        public string UserListId { get; }

        /// <summary>Whether this instance contains a resource name with a known pattern.</summary>
        public bool IsKnownPattern => Type != ResourceNameType.Unparsed;

        /// <summary>The string representation of the resource name.</summary>
        /// <returns>The string representation of the resource name.</returns>
        public override string ToString()
        {
            switch (Type)
            {
                case ResourceNameType.Unparsed: return UnparsedResource.ToString();
                case ResourceNameType.CustomerUserListPartnerCustomer: return s_customerUserListPartnerCustomer.Expand(CustomerId, $"{UserListId}~{PartnerCustomerId}");
                default: throw new sys::InvalidOperationException("Unrecognized resource-type.");
            }
        }

        /// <summary>Returns a hash code for this resource name.</summary>
        public override int GetHashCode() => ToString().GetHashCode();

        /// <inheritdoc/>
        public override bool Equals(object obj) => Equals(obj as PartnerMatchUserListViewName);

        /// <inheritdoc/>
        public bool Equals(PartnerMatchUserListViewName other) => ToString() == other?.ToString();

        /// <summary>Determines whether two specified resource names have the same value.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is the same as the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator ==(PartnerMatchUserListViewName a, PartnerMatchUserListViewName b) => ReferenceEquals(a, b) || (a?.Equals(b) ?? false);

        /// <summary>Determines whether two specified resource names have different values.</summary>
        /// <param name="a">The first resource name to compare, or null.</param>
        /// <param name="b">The second resource name to compare, or null.</param>
        /// <returns>
        /// true if the value of <paramref name="a"/> is different from the value of <paramref name="b"/>; otherwise,
        /// false.
        /// </returns>
        public static bool operator !=(PartnerMatchUserListViewName a, PartnerMatchUserListViewName b) => !(a == b);
    }

    public partial class PartnerMatchUserListView
    {
        /// <summary>
        /// <see cref="PartnerMatchUserListViewName"/>-typed view over the <see cref="ResourceName"/> resource name
        /// property.
        /// </summary>
        internal PartnerMatchUserListViewName ResourceNameAsPartnerMatchUserListViewName
        {
            get => string.IsNullOrEmpty(ResourceName) ? null : PartnerMatchUserListViewName.Parse(ResourceName, allowUnparsed: true);
            set => ResourceName = value?.ToString() ?? "";
        }

        /// <summary>
        /// <see cref="UserListName"/>-typed view over the <see cref="UserList"/> resource name property.
        /// </summary>
        internal UserListName UserListAsUserListName
        {
            get => string.IsNullOrEmpty(UserList) ? null : UserListName.Parse(UserList, allowUnparsed: true);
            set => UserList = value?.ToString() ?? "";
        }
    }
}
