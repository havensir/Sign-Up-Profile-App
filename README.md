# .NET MAUI Signup & Profile App

## Overview
This project is a .NET MAUI mobile application that implements a simple Signup Page and Profile Page using URI-based navigation with Shell.

## Features

### Signup Page
- Input fields for Username, Email, Password, and Confirm Password
- Form validation:
  - All fields required
  - Passwords must match
  - Basic email validation
- Displays error messages when validation fails
- Navigates to Profile Page using `Shell.Current.GoToAsync()`

### Profile Page
- Displays Username and Email
- Shows signup success message
- Does not display password (security)
- Sign-out button navigates back to Signup Page

## Navigation
- Uses URI-based navigation
- Passes data via query parameters
- Retrieves data using `[QueryProperty]`
- Routes registered in `AppShell.xaml`

## Technologies
- .NET MAUI
- C#
- XAML
- Shell Navigation
