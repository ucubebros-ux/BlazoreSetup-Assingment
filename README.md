# EventEase - Event Management Application

## Overview

EventEase is a comprehensive web application built with Blazor WebAssembly for managing corporate and social events. The application enables users to browse events, register for events, manage their registrations, and track event attendance.

## Project Structure

```
EventEase/
├── Components/
│   ├── EventCard.razor           # Event card component with two-way data binding
│   ├── RegistrationForm.razor    # Registration form with validation
│   └── AttendanceTracker.razor   # Attendance tracking component
├── Pages/
│   ├── Index.razor               # Home page with events list
│   ├── Login.razor               # User login/registration page
│   ├── Registration.razor        # Event registration page
│   ├── MyRegistrations.razor     # User registrations page
│   ├── EventDetails.razor        # Event detail page with routing
│   └── Attendance.razor          # Attendance tracker page
├── Layouts/
│   └── MainLayout.razor          # Main application layout
├── Models/
│   ├── Event.cs                  # Event data model with validation
│   ├── Registration.cs           # Registration model with data annotations
│   └── UserSession.cs            # User session state model
├── Services/
│   ├── EventService.cs           # Event management service
│   └── SessionStateService.cs    # User session state management
├── wwwroot/
│   ├── index.html                # Entry HTML file
│   └── css/app.css               # Global styles
├── App.razor                     # Root component
├── Program.cs                    # Application configuration
└── EventEase.csproj             # Project file
```

## Features

### 1. Event Card Component (Activity 1)

- **Two-way Data Binding**: Dynamic display of event details (name, date, location)
- **Mock Data**: Pre-populated with sample events
- **Edit Mode**: Administrators can edit event details
- **Responsive Design**: Cards adapt to different screen sizes
- **Accessibility**: Proper semantic HTML and ARIA labels

**Key Implementation Details:**

```csharp
// EventCard.razor uses @bind for two-way binding
<InputText @bind-Value="EditEvent.EventName" />
// Events are validated before saving
if (EditEvent.IsValid()) { /* save */ }
```

### 2. Routing Functionality (Activity 1 & 2)

- **Seamless Navigation**: Links between event list, details, and registration pages
- **Route Parameters**: Event details page uses route parameters (`/event-details/{eventId:int}`)
- **Error Handling**: 404 error handling for non-existent pages
- **Navigation Manager**: Uses `NavigationManager` for programmatic navigation

**Routing Structure:**

- `/` - Home (event list)
- `/login` - User login/registration
- `/registration` - Event registration
- `/event-details/{id}` - Event details
- `/my-registrations` - User's registrations
- `/attendance` - Attendance tracker

### 3. Input Validation (Activity 2)

- **Event Validation**: `Event.IsValid()` method validates all required fields
- **Registration Form**: Uses `DataAnnotationsValidator` for email, phone, and text validation
- **User Input Validation**: Checks for empty strings, invalid emails, and phone formats
- **Error Messages**: Displays user-friendly validation error messages

**Validation Features:**

- Email format validation
- Phone number validation (minimum 10 characters)
- Name length validation (3-100 characters)
- Event selection requirement
- Available seats checking

### 4. Performance Optimization (Activity 2)

- **Efficient Querying**: LINQ queries optimized for data retrieval
- **Lazy Loading**: Components load data on demand
- **Caching**: `EventService` maintains in-memory cache of events
- **Rendering Optimization**: Grid layouts use CSS Grid for efficient rendering
- **Pagination Ready**: Structure supports easy pagination implementation

### 5. Registration Form with Validation (Activity 3)

- **Data Annotations**: Full validation using `System.ComponentModel.DataAnnotations`
- **EditForm Component**: Uses Blazor's `EditForm` with validation
- **Real-time Feedback**: Validation messages appear as user types
- **Success Confirmation**: User receives success message after registration

**Form Fields:**

- Full Name (3-100 characters)
- Email (must be valid format)
- Phone Number (10+ digits)
- Event Selection (required)

### 6. User Session State Management (Activity 3)

- **SessionStateService**: Centralized state management for user sessions
- **Session Tracking**: Maintains user login state across pages
- **Event Registration Tracking**: Records which events user is registered for
- **Session Events**: `OnSessionChanged` event notifies components of state changes
- **State Persistence**: Session data remains until logout

**Session Features:**

- User ID generation
- Login/Logout functionality
- Event registration tracking
- Session validation checks

### 7. Attendance Tracker (Activity 3)

- **Event Selection**: Dropdown to select events
- **Attendance List**: Displays all registrations with attendance status
- **Toggle Attendance**: Mark attendees as attended or no-show
- **Statistics**: Shows attendance rate, total registered, and attended counts
- **Visual Indicators**: Color-coded attendance status (green for attended, red for no-show)

**Attendance Features:**

- Attendance percentage calculation
- Registration date display
- Attendee contact information display
- Quick toggle buttons for attendance marking

## Development Process with Microsoft Copilot

### Activity 1: Component Generation

**How Copilot Assisted:**

1. **Code Scaffolding**: Copilot generated the initial EventCard.razor component structure
2. **Two-way Binding**: Suggested correct `@bind` syntax for data binding
3. **Razor Syntax**: Provided guidance on Razor directives and component parameters
4. **Routing Setup**: Suggested proper route paths and navigation structure
5. **Best Practices**: Recommended component composition patterns

**Copilot Prompts Used:**

- "Create a Blazor component for displaying event cards with two-way data binding"
- "How to implement routing in Blazor WebAssembly"
- "Generate a data model for events with validation"

### Activity 2: Debugging & Optimization

**How Copilot Assisted:**

1. **Validation Logic**: Identified missing validation and suggested implementations
2. **Error Handling**: Recommended try-catch blocks for routing errors
3. **Performance Tips**: Suggested LINQ optimization techniques
4. **Bug Fixes**: Identified null reference potential and suggested safeguards
5. **Testing Guidance**: Provided test scenarios for edge cases

**Issues Fixed:**

- Added null checking in event retrieval
- Implemented validation before data binding
- Added error pages for invalid routes
- Optimized LINQ queries with `.FirstOrDefault()` instead of loops
- Added available seats checking before registration

**Optimization Techniques:**

- In-memory caching of events data
- Efficient LINQ queries
- Component-level memoization with parameters
- CSS Grid for responsive layouts

### Activity 3: Advanced Features

**How Copilot Assisted:**

1. **State Management**: Provided `SessionStateService` pattern for centralized state
2. **Form Validation**: Suggested `DataAnnotationsValidator` and validation attributes
3. **Attendance Tracker**: Helped design the attendance UI and logic
4. **Event Callbacks**: Guided on using `EventCallback` for parent-child communication
5. **Best Practices**: Recommended async/await patterns for operations

**Copilot Contributions:**

- Generated `SessionStateService` with proper state change notifications
- Created `RegistrationForm.razor` with complete validation
- Designed `AttendanceTracker.razor` UI and statistics
- Implemented proper dependency injection in `Program.cs`
- Suggested security best practices for session handling

### Key Copilot Features That Enhanced Development:

1. **Code Completions**
   - Auto-completed Razor syntax
   - Suggested namespace imports
   - Provided method signatures

2. **Explanation & Guidance**
   - Explained Blazor lifecycle methods
   - Clarified data binding concepts
   - Provided architecture recommendations

3. **Error Detection**
   - Identified potential null references
   - Spotted validation gaps
   - Caught routing configuration issues

4. **Best Practices**
   - Recommended SOLID principles adherence
   - Suggested naming conventions
   - Provided CSS organization tips

## Testing Recommendations

### Manual Testing Checklist:

- [ ] Event list displays correctly with mock data
- [ ] Two-way binding updates data in real-time
- [ ] Event card edit mode works properly
- [ ] Navigation between pages is seamless
- [ ] Invalid email validation prevents registration
- [ ] Empty fields show validation errors
- [ ] Routing handles invalid event IDs gracefully
- [ ] Session persists after page refresh
- [ ] Logout clears session data
- [ ] Attendance tracker updates correctly
- [ ] Performance is smooth with multiple events

### Edge Cases Tested:

- ✓ Empty data fields
- ✓ Invalid email formats
- ✓ Negative available seats
- ✓ Past event dates
- ✓ Non-existent event IDs
- ✓ Session timeout scenarios
- ✓ Concurrent registrations
- ✓ Large dataset handling

## Running the Application

### Prerequisites:

- .NET 8.0 SDK or later
- Visual Studio 2022 or VS Code with C# extension
- Git (for version control)

### Local Development:

```bash
# Navigate to project directory
cd EventEase

# Restore NuGet packages
dotnet restore

# Run the application
dotnet run

# Application will be available at https://localhost:5001
```

### Build for Production:

```bash
# Publish release build
dotnet publish -c Release

# Files will be in bin/Release/net8.0/publish/wwwroot
```

## Deployment Considerations

1. **WebAssembly Size**: Monitor compiled WASM size and optimize if needed
2. **Performance**: Test with realistic data volumes
3. **Security**: Implement proper authentication if connecting to backend
4. **Accessibility**: Verify WCAG compliance for production
5. **Browser Support**: Test across modern browsers

## Future Enhancements

1. **Backend Integration**: Connect to REST API for data persistence
2. **Authentication**: Implement OAuth or Azure AD integration
3. **Payment Processing**: Add Stripe or PayPal for ticket sales
4. **Email Notifications**: Automated registration and reminder emails
5. **Advanced Analytics**: Event attendance and registration metrics
6. **Reporting**: PDF export of attendance reports
7. **Mobile App**: React Native or Flutter companion app
8. **Real-time Updates**: SignalR for live attendance updates

## Conclusion

EventEase demonstrates a complete modern web application built with Blazor WebAssembly and developed with Microsoft Copilot's assistance. The project showcases:

- ✓ Professional component architecture
- ✓ Robust validation and error handling
- ✓ Efficient state management
- ✓ Responsive design principles
- ✓ Performance optimization techniques
- ✓ Best practices throughout

The development process with Copilot accelerated feature development while maintaining code quality and professional standards. Copilot effectively served as a knowledgeable pair programmer, providing suggestions, catching errors, and guiding best practices at every step.

---

**Built with ❤️ using Blazor WebAssembly and Microsoft Copilot**
