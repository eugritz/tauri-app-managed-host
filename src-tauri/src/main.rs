// Prevents additional console window on Windows in release, DO NOT REMOVE!!
#![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]

extern "C" fn empty_callback() {}

fn main() {
    // Файл main.rs можно использовать для отладки Rust без .NET
    tauri_app_lib::run_main(empty_callback)
}
