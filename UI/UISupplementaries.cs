using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader.UI;
using Terraria.UI;
using Terraria.UI.Chat;
using tModPorter;

namespace V2.UI
{
	public static class UISupplementaries
	{
		/// <summary>
		/// Draws a hovering tooltip with a tile-based bounding box.<br/>
		/// This exists to replicate the functions of <see cref="UICommon.TooltipMouseText"/>, except way better, because it:<br/>
		/// - Makes use of <see cref="TextSnippet"/>s instead of <see cref="string"/>s, preserving the effects of chat tags.<br/>
		/// - Allows you to choose what bounding box is utilized, unlike the original method.<br/>
		/// </summary>
		/// <param name="spriteBatch">Virtually always refers to <see cref="Main.spriteBatch"/>.</param>
		/// <param name="boundingBox">The bounding box tileset to be used for this tooltip.</param>
		/// <param name="boundingBoxTileSize">The size of each square tile in the bounding box tileset, in pixels.</param>
		/// <param name="boundingBoxDrawColor">The color to use for drawing the bounding box.<br/>In most cases, you will want to set this to <see cref="Color.White"/>.</param>
		/// <param name="text">The text to be drawn in this tooltip!</param>
		/// <param name="baseTextColor">The color to use for drawing the bounding box.<br/>In standard cases, you will want to set this to <see cref="Color.White"/>.</param>
		/// <param name="baseShadowColor">The color to use for drawing the bounding box.<br/>In standard cases, you will want to set this to <see cref="Color.Black"/>.</param>
		/// <param name="maxWidth">The maximum width of this tooltip, in pixels. Used for text wrapping.</param>
		/// <param name="maxLines">The maximum number of lines this tooltip can have.</param>
		public static void DrawMouseTooltipWithTilesBoundingBox(SpriteBatch spriteBatch, Texture2D boundingBox, float boundingBoxTileSize,
			Color boundingBoxDrawColor, string text, Color baseTextColor, Color baseShadowColor, float maxWidth, int maxLines)
		{
			List<List<TextSnippet>> smartWrappedText = Utils.WordwrapStringSmart(
				text,
				Color.White * (Main.mouseTextColor / 255f), // this is to emulate the light pulsin' effect which vanilla text has
				FontAssets.MouseText.Value,
				(int)maxWidth,
				maxLines
			);

			Vector2 largestLineSize = Vector2.Zero;
			foreach (List<TextSnippet> line in smartWrappedText)
			{
				Vector2 lineMeasurement = ChatManager.GetStringSize(FontAssets.MouseText.Value, [.. line], Vector2.One);
				// the vertical (Y) measurement will always be the same. therefore, we only give a shit about the width of these lines, for wrappin' purposes
				if (lineMeasurement.X > largestLineSize.X)
					largestLineSize = lineMeasurement;
			}

			Vector2 mouseOffset = new Vector2(10, 10);
			int maxWidthInTiles = (int)Math.Ceiling(maxWidth / boundingBoxTileSize);
			int widthInTiles = Math.Min((int)Math.Ceiling((largestLineSize.X + 20) / boundingBoxTileSize), maxWidthInTiles);
			float actualProjectedWidth = (float)(widthInTiles + 1) * boundingBoxTileSize;
			float actualProjectedHeight = (float)(smartWrappedText.Count + 1) * boundingBoxTileSize;

			// these are to prevent the tooltip from reachin' outside the screen and thus bein' partially unreadable
			if ((float)mouseOffset.X + Main.MouseScreen.X + (float)actualProjectedWidth > Main.screenWidth)
				mouseOffset.X = (int)(Main.screenWidth - Main.MouseScreen.X - (float)actualProjectedWidth);
			if ((float)mouseOffset.Y + Main.MouseScreen.Y + (float)actualProjectedHeight > Main.screenHeight)
				mouseOffset.Y = (int)(Main.screenHeight - Main.MouseScreen.Y - (float)actualProjectedHeight);

			for (int y = 0; y <= smartWrappedText.Count; y++)
			{
				for (int x = 0; x <= widthInTiles; x++)
				{
					int targetSheetTileX = x == 0 ? 0 : (x < widthInTiles ? (int)boundingBoxTileSize + 2 : (int)(boundingBoxTileSize * 2) + 4);
					int targetSheetTileY = y == 0 ? 0 : (y < smartWrappedText.Count ? 32 : 64);
					Main.spriteBatch.Draw(
						boundingBox,
						Main.MouseScreen + mouseOffset + new Vector2(
							30 * x,
							30 * y
						),
						new Rectangle(
							targetSheetTileX,
							targetSheetTileY,
							30,
							30
						),
						boundingBoxDrawColor,
						0f,
						default,
						1f,
						SpriteEffects.None,
						0f
					);
				}
			}
			int lineBeingDrawn = 0;
			foreach (List<TextSnippet> line in smartWrappedText)
			{
				ChatManager.DrawColorCodedStringWithShadow(
					spriteBatch,
					FontAssets.MouseText.Value,
					[.. line],
					Main.MouseScreen + mouseOffset + new Vector2(15, 15 + (30 * lineBeingDrawn)),
					0f,
					baseTextColor,
					baseShadowColor,
					Vector2.Zero,
					Vector2.One,
					out _
				);
				lineBeingDrawn++;
			}
			Main.mouseText = true;
		}
	}
}
