#region HEADER
// File: ui_helper.cs
// Project: CV_Analyser
// Description: Reusable atomic UI helper methods for common form interactions
#endregion

#region LIBRARIES
using System;
using System.Drawing;
using System.Windows.Forms;
#endregion

namespace CV_Analyser.Frontend.Atoms
{
    #region CLASSES
    // Provides reusable UI interaction patterns shared across forms
    internal static class C_Ui_Helper
    {
        #region FUNCTIONS
        /// <summary>
        /// Replaces a PictureBox image with a freshly rendered vector icon and disposes the previous bitmap.
        /// </summary>
        public static void F_Set_Vector_Icon(PictureBox p_picture_box, VectorIconKind p_kind, int p_size_px, Color p_stroke_color)
        {
            if (p_picture_box == null)
            {
                return;
            }

            Image previous = p_picture_box.Image;
            p_picture_box.Image = C_Vector_Icons.Render(p_kind, p_size_px, p_stroke_color);
            if (previous != null && !object.ReferenceEquals(previous, p_picture_box.Image))
            {
                previous.Dispose();
            }
        }

        /// <summary>
        /// Applies the themed eye icon matching the current password visibility state.
        /// </summary>
        public static void F_Apply_Eye_Icon(PictureBox p_picture_box, bool p_is_visible)
        {
            if (p_picture_box == null)
            {
                return;
            }

            int iconSize = 18;
            if (p_picture_box.Width > 0 && p_picture_box.Height > 0)
            {
                iconSize = Math.Max(16, Math.Min(24, Math.Min(p_picture_box.Width, p_picture_box.Height) - 4));
            }

            VectorIconKind kind = p_is_visible ? VectorIconKind.EyeOpen : VectorIconKind.EyeClosed;
            F_Set_Vector_Icon(p_picture_box, kind, iconSize, C_Theme.TextSecondary);
        }

        // Toggles password visibility on a textbox and updates the eye vector icon
        public static bool F_Toggle_Password_Visibility(TextBox p_text_box, PictureBox p_picture_box, bool p_is_active)
        {
            if (p_text_box == null)
            {
                return p_is_active;
            }

            bool nextActive;
            if (p_is_active)
            {
                p_text_box.PasswordChar = '*';
                nextActive = false;
            }
            else
            {
                p_text_box.PasswordChar = '\0';
                nextActive = true;
            }

            F_Apply_Eye_Icon(p_picture_box, nextActive);
            return nextActive;
        }
        #endregion
    }
    #endregion
}
