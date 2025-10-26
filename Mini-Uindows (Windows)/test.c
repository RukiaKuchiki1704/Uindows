#include <gtk/gtk.h>
#include <windows.h>
#include <stdlib.h>  // for system()

// Load CSS after window creation
static void load_css(void) {
    GtkCssProvider *provider = gtk_css_provider_new();
    gtk_css_provider_load_from_path(provider, "C:/Users/shubham/.config/gtk-4.0/gtk.css");
    gtk_style_context_add_provider_for_display(
        gdk_display_get_default(),
        GTK_STYLE_PROVIDER(provider),
        GTK_STYLE_PROVIDER_PRIORITY_APPLICATION
    );
    g_object_unref(provider);
}

// Simple icon button creation
GtkWidget* create_icon_button(const char *icon_path, const char *tooltip) {
    GtkWidget *button = gtk_button_new();
    GtkWidget *image = gtk_image_new_from_file(icon_path);
    gtk_button_set_child(GTK_BUTTON(button), image);
    gtk_widget_set_tooltip_text(button, tooltip);

    gtk_widget_set_margin_top(button, 8);
    gtk_widget_set_margin_bottom(button, 8);
    gtk_widget_set_margin_start(button, 8);
    gtk_widget_set_margin_end(button, 8);

    gtk_widget_set_size_request(button, 64, 64);

    // FIX: prevent stretching
    gtk_widget_set_hexpand(button, FALSE);
    gtk_widget_set_vexpand(button, FALSE);
    gtk_widget_set_halign(button, GTK_ALIGN_START);
    gtk_widget_set_valign(button, GTK_ALIGN_START);

    return button;
}

// Start button callback
static void on_start_clicked(GtkWidget *widget, gpointer data) {
    // Opens File Explorer (closest to Windows Start)
    ShellExecute(NULL, "open", "explorer.exe", NULL, NULL, SW_SHOWNORMAL);
}

// Search button callback
static void on_search_clicked(GtkWidget *widget, gpointer data) {
    // Opens Windows Search
    system("start ms-search:");
}

static void app_activate(GApplication *app, gpointer user_data) {
    // Create main window
    GtkWidget *window = gtk_application_window_new(GTK_APPLICATION(app));
    gtk_window_set_title(GTK_WINDOW(window), "Mini Uindows");
    gtk_window_set_default_size(GTK_WINDOW(window), 1000, 600);

    // Load CSS AFTER window is created
    load_css();

    // Vertical box: Desktop + Taskbar
    GtkWidget *vbox = gtk_box_new(GTK_ORIENTATION_VERTICAL, 0);
    gtk_window_set_child(GTK_WINDOW(window), vbox);

    // Desktop area (expandable)
    GtkWidget *desktop = gtk_box_new(GTK_ORIENTATION_HORIZONTAL, 10);
    gtk_widget_set_hexpand(desktop, TRUE);
    gtk_widget_set_vexpand(desktop, TRUE);

    // Example icons
    GtkWidget *icon1 = create_icon_button("C:/Users/shubham/Desktop/Notepad.png", "Notepad");
    GtkWidget *icon2 = create_icon_button("C:/Users/shubham/Desktop/Chrome.png", "Chrome");
    GtkWidget *icon3 = create_icon_button("C:/Users/shubham/Desktop/Explorer.png", "Explorer");

    // Pack icons in a vertical box for top-left corner
    GtkWidget *icon_box = gtk_box_new(GTK_ORIENTATION_VERTICAL, 10);
    gtk_box_append(GTK_BOX(icon_box), icon1);
    gtk_box_append(GTK_BOX(icon_box), icon2);
    gtk_box_append(GTK_BOX(icon_box), icon3);

    // Align icon_box to top-left
    gtk_widget_set_halign(icon_box, GTK_ALIGN_START);
    gtk_widget_set_valign(icon_box, GTK_ALIGN_START);

    // Append the icon box to desktop
    gtk_box_append(GTK_BOX(desktop), icon_box);

    gtk_box_append(GTK_BOX(vbox), desktop);

    // Taskbar
    GtkWidget *taskbar = gtk_box_new(GTK_ORIENTATION_HORIZONTAL, 5);
    gtk_widget_set_size_request(taskbar, -1, 40); // 40px height
    gtk_widget_set_margin_top(taskbar, 2);
    gtk_widget_set_margin_bottom(taskbar, 2);
    gtk_widget_set_margin_start(taskbar, 2);
    gtk_widget_set_margin_end(taskbar, 2);

    // Left buttons: Start + Search
    GtkWidget *start_button = gtk_button_new_with_label("Start");
    GtkWidget *search_button = gtk_button_new_with_label("Search");

    // Connect callbacks
    g_signal_connect(start_button, "clicked", G_CALLBACK(on_start_clicked), NULL);
    g_signal_connect(search_button, "clicked", G_CALLBACK(on_search_clicked), NULL);

    gtk_box_append(GTK_BOX(taskbar), start_button);
    gtk_box_append(GTK_BOX(taskbar), search_button);

    // Spacer to push time to the right
    GtkWidget *spacer = gtk_box_new(GTK_ORIENTATION_HORIZONTAL, 0);
    gtk_widget_set_hexpand(spacer, TRUE);
    gtk_box_append(GTK_BOX(taskbar), spacer);

    // Right-aligned time
    GtkWidget *time_label = gtk_label_new("13:30");
    gtk_box_append(GTK_BOX(taskbar), time_label);

    gtk_box_append(GTK_BOX(vbox), taskbar);

    // Show window
    gtk_window_present(GTK_WINDOW(window));
}

int main(int argc, char **argv) {
    GtkApplication *app = gtk_application_new("com.uindows.test", G_APPLICATION_DEFAULT_FLAGS);
    g_signal_connect(app, "activate", G_CALLBACK(app_activate), NULL);
    int status = g_application_run(G_APPLICATION(app), argc, argv);
    g_object_unref(app);
    return status;
}
