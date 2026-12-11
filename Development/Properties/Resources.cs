// --------------------------------------------------------------------------
// Gurux Ltd
//
// Copyright (c) Gurux Ltd.
//
// This file is part of Gurux Device Framework.
//
// Commit: $Format:%H$
// Date:   $Format:%cI$
//
// This software is available under either of the following licenses:
//
// 1. GNU General Public License, version 2 only (GPL-2.0-only).
//    See the LICENSE file included with this distribution.
//
// 2. A commercial license granted by Gurux Ltd under a separate written
//    agreement. Use under this option requires a valid commercial license
//    and is governed by the terms of that agreement.
//
// If you have not obtained a commercial license from Gurux Ltd,
// use of this software is governed by GPL-2.0-only.
//
// Commercial licensing: https://www.gurux.fi/
//
// SPDX-License-Identifier: GPL-2.0-only OR LicenseRef-Gurux-Commercial
// --------------------------------------------------------------------------
using System.Globalization;
using System.Resources;

namespace Gurux.Compression.Properties
{
    /// <summary>Provides typed access to localized validation, cancellation and decoding messages.</summary>
    internal static class Resources
    {
        /// <summary>Resolves the embedded neutral resources and optional culture-specific satellites.</summary>
        private static readonly ResourceManager _manager = new ResourceManager("Gurux.Compression.Properties.Resources", typeof(Resources).Assembly);

        /// <summary>Gets the localized BitBufferExpectedDigits message.</summary>
        public static string BitBufferExpectedDigits => Get(nameof(BitBufferExpectedDigits));

        /// <summary>Gets the localized CodewordSizeRange message.</summary>
        public static string CodewordSizeRange => Get(nameof(CodewordSizeRange));

        /// <summary>Gets the localized CompressionStoppedTrace message.</summary>
        public static string CompressionStoppedTrace => Get(nameof(CompressionStoppedTrace));

        /// <summary>Gets the localized DecoderCodewordOutOfRange message.</summary>
        public static string DecoderCodewordOutOfRange => Get(nameof(DecoderCodewordOutOfRange));

        /// <summary>Gets the localized DecoderCodewordWidthExceeded message.</summary>
        public static string DecoderCodewordWidthExceeded => Get(nameof(DecoderCodewordWidthExceeded));

        /// <summary>Gets the localized DecoderExtendedExceedsMaximum message.</summary>
        public static string DecoderExtendedExceedsMaximum => Get(nameof(DecoderExtendedExceedsMaximum));

        /// <summary>Gets the localized DecoderExtensionRequiresCodeword message.</summary>
        public static string DecoderExtensionRequiresCodeword => Get(nameof(DecoderExtensionRequiresCodeword));

        /// <summary>Gets the localized DecoderHistoryOverflow message.</summary>
        public static string DecoderHistoryOverflow => Get(nameof(DecoderHistoryOverflow));

        /// <summary>Gets the localized DecoderHistoryUnderflow message.</summary>
        public static string DecoderHistoryUnderflow => Get(nameof(DecoderHistoryUnderflow));

        /// <summary>Gets the localized DecoderOrdinalWidthExceeded message.</summary>
        public static string DecoderOrdinalWidthExceeded => Get(nameof(DecoderOrdinalWidthExceeded));

        /// <summary>Gets the localized DecoderPreviousCodewordNotFound message.</summary>
        public static string DecoderPreviousCodewordNotFound => Get(nameof(DecoderPreviousCodewordNotFound));

        /// <summary>Gets the localized DecoderRequiresFlush message.</summary>
        public static string DecoderRequiresFlush => Get(nameof(DecoderRequiresFlush));

        /// <summary>Gets the localized DecoderSpecialPreviousToken message.</summary>
        public static string DecoderSpecialPreviousToken => Get(nameof(DecoderSpecialPreviousToken));

        /// <summary>Gets the localized DecoderStepUpMissingToken message.</summary>
        public static string DecoderStepUpMissingToken => Get(nameof(DecoderStepUpMissingToken));

        /// <summary>Gets the localized DecoderUncreatedExceedsMaximum message.</summary>
        public static string DecoderUncreatedExceedsMaximum => Get(nameof(DecoderUncreatedExceedsMaximum));

        /// <summary>Gets the localized DecoderUncreatedRequiresPrevious message.</summary>
        public static string DecoderUncreatedRequiresPrevious => Get(nameof(DecoderUncreatedRequiresPrevious));

        /// <summary>Gets the localized DecoderUnsupportedTransparent message.</summary>
        public static string DecoderUnsupportedTransparent => Get(nameof(DecoderUnsupportedTransparent));

        /// <summary>Gets the localized DecompressionEnded message.</summary>
        public static string DecompressionEnded => Get(nameof(DecompressionEnded));

        /// <summary>Gets the localized DecompressionStoppedTrace message.</summary>
        public static string DecompressionStoppedTrace => Get(nameof(DecompressionStoppedTrace));

        /// <summary>Gets the localized DifferentStreamsRequired message.</summary>
        public static string DifferentStreamsRequired => Get(nameof(DifferentStreamsRequired));

        /// <summary>Gets the localized EncoderHistoryOverflow message.</summary>
        public static string EncoderHistoryOverflow => Get(nameof(EncoderHistoryOverflow));

        /// <summary>Gets the localized InternalDictionaryCapacityExceeded message.</summary>
        public static string InternalDictionaryCapacityExceeded => Get(nameof(InternalDictionaryCapacityExceeded));

        /// <summary>Gets the localized InternalInvalidObjectType message.</summary>
        public static string InternalInvalidObjectType => Get(nameof(InternalInvalidObjectType));

        /// <summary>Gets the localized InternalInvalidStringExtensionLength message.</summary>
        public static string InternalInvalidStringExtensionLength => Get(nameof(InternalInvalidStringExtensionLength));

        /// <summary>Gets the localized InternalInvalidStringLengthOption message.</summary>
        public static string InternalInvalidStringLengthOption => Get(nameof(InternalInvalidStringLengthOption));

        /// <summary>Gets the localized InternalNonzeroFlushPadding message.</summary>
        public static string InternalNonzeroFlushPadding => Get(nameof(InternalNonzeroFlushPadding));

        /// <summary>Gets the localized InternalTruncatedToken message.</summary>
        public static string InternalTruncatedToken => Get(nameof(InternalTruncatedToken));

        /// <summary>Gets the localized InvalidBinaryCharacter message.</summary>
        public static string InvalidBinaryCharacter => Get(nameof(InvalidBinaryCharacter));

        /// <summary>Gets the localized OrdinalSizeRange message.</summary>
        public static string OrdinalSizeRange => Get(nameof(OrdinalSizeRange));

        /// <summary>Gets the localized ReadableStreamRequired message.</summary>
        public static string ReadableStreamRequired => Get(nameof(ReadableStreamRequired));

        /// <summary>Gets the localized WritableStreamRequired message.</summary>
        public static string WritableStreamRequired => Get(nameof(WritableStreamRequired));

        /// <summary>Gets the localized DecoderPacketTrailingData message.</summary>
        public static string DecoderPacketTrailingData => Get(nameof(DecoderPacketTrailingData));

        /// <summary>Gets the localized DecoderPacketReinit message.</summary>
        public static string DecoderPacketReinit => Get(nameof(DecoderPacketReinit));

        /// <summary>Finds a complete message using the current user-interface culture.</summary>
        /// <param name="key">The resource key identifying the message.</param>
        /// <returns>The localized message, falling back to the neutral English resource.</returns>
        /// <exception cref="MissingManifestResourceException">The requested message is not present in the embedded resources.</exception>
        private static string Get(string key)
        {
            return _manager.GetString(key, CultureInfo.CurrentUICulture) ?? throw new MissingManifestResourceException(key);
        }
    }
}
