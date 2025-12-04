# SevenCrores Elevators Website

A professional, modern, and fully responsive elevator company website built with ASP.NET Core, featuring a dark metropolitan design with luxurious gold accents.

## 🎨 Design Features

- **Color Palette:**
  - Dark Aqua (#116466) - Primary accent
  - Gold (#d9b44a) - Highlights and CTAs
  - Charcoal (#2c2c2c) - Base background
  - Gray (#cccccc) - Secondary text

- **Design Style:** Trendy & Metropolitan with dark, luxurious, corporate tone
- **Typography:** Montserrat/Poppins for headings, Open Sans/Lato for body text
- **Animations:** Smooth scroll reveals, hover effects, and transitions

## 🚀 Features

- **Fully Responsive:** Optimized for desktop, tablet, and mobile devices
- **Modern UI/UX:** Clean sectional layout inspired by premium elevator brands
- **Contact Form:** Integrated with ASP.NET Core backend and SQLite database
- **SEO Optimized:** Proper meta tags and semantic HTML
- **Accessibility:** ARIA labels, keyboard navigation, high-contrast design
- **Performance:** Optimized assets, smooth animations

## 📋 Sections

1. **Hero Section** - Eye-catching elevator display with CTA
2. **About Section** - Company introduction and core values
3. **Products Section** - 6 elevator types with specifications
4. **Features Section** - Key technological features
5. **Technology Section** - Innovation and engineering highlights
6. **Quality & Safety** - Certifications and standards
7. **Projects Section** - Industry sectors served
8. **Contact Section** - Contact form and company information

## 🛠️ Technology Stack

- **Frontend:**
  - HTML5
  - CSS3 (Custom styles with CSS Grid and Flexbox)
  - JavaScript (ES6+)
  - Font Awesome 6.4.0
  - Google Fonts (Montserrat, Open Sans)

- **Backend:**
  - ASP.NET Core 9.0 (Razor Pages)
  - Entity Framework Core 9.0
  - SQLite Database

## 📦 Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later
- A code editor (Visual Studio, VS Code, or Rider)
- Git (optional, for version control)

## 🔧 Installation & Setup

### 1. Clone or Download the Project

```bash
cd C:\Users\sidde\CascadeProjects\SevenCroresElevators
```

### 2. Restore NuGet Packages

```bash
dotnet restore
```

### 3. Build the Project

```bash
dotnet build
```

### 4. Run the Application

```bash
dotnet run
```

The application will start and be available at:
- HTTPS: `https://localhost:5001`
- HTTP: `http://localhost:5000`

### 5. Access the Website

Open your browser and navigate to `https://localhost:5001`

## 📁 Project Structure

```
SevenCroresElevators/
├── Data/
│   └── ApplicationDbContext.cs      # Database context
├── Models/
│   └── ContactMessage.cs            # Contact form model
├── Pages/
│   ├── Shared/
│   │   └── _Layout.cshtml          # Main layout with header/footer
│   ├── Index.cshtml                # Homepage content
│   └── Index.cshtml.cs             # Homepage logic & form handler
├── wwwroot/
│   ├── css/
│   │   └── styles.css              # Custom styles
│   └── js/
│       └── main.js                 # JavaScript functionality
├── Program.cs                       # Application entry point
├── SevenCroresElevators.csproj     # Project file
└── README.md                        # This file
```

## 💾 Database

The application uses SQLite for storing contact form submissions. The database file (`sevencrores.db`) is automatically created in the project root on first run.

### Contact Messages Table

| Column | Type | Description |
|--------|------|-------------|
| Id | Integer | Primary key |
| Name | String(100) | Contact name |
| Email | String(100) | Email address |
| Phone | String(20) | Phone number |
| Message | String(1000) | Message content |
| SubmittedAt | DateTime | Submission timestamp |

## 🎯 Contact Form

The contact form is fully functional and includes:
- Client-side validation
- Server-side validation
- Database storage
- Success/error notifications
- AJAX submission (no page reload)

## 🌐 Deployment

### Deploy to Azure App Service

1. **Create an Azure App Service:**
   ```bash
   az webapp create --resource-group YourResourceGroup --plan YourAppServicePlan --name sevencrores-elevators --runtime "DOTNET|9.0"
   ```

2. **Publish the application:**
   ```bash
   dotnet publish -c Release -o ./publish
   ```

3. **Deploy to Azure:**
   ```bash
   az webapp deployment source config-zip --resource-group YourResourceGroup --name sevencrores-elevators --src ./publish.zip
   ```

### Deploy to IIS (Windows Server)

1. Publish the application:
   ```bash
   dotnet publish -c Release -o C:\inetpub\wwwroot\sevencrores
   ```

2. Create an IIS application pool targeting .NET CLR version "No Managed Code"

3. Create a new website in IIS pointing to the publish folder

4. Ensure the application pool identity has read/write permissions to the database folder

### Deploy to Linux (with Nginx)

1. Publish the application:
   ```bash
   dotnet publish -c Release -o /var/www/sevencrores
   ```

2. Configure Nginx as a reverse proxy

3. Create a systemd service file for the application

4. Start and enable the service:
   ```bash
   sudo systemctl start sevencrores
   sudo systemctl enable sevencrores
   ```

## 🔒 Security Considerations

- Update the connection string in production
- Enable HTTPS in production
- Implement rate limiting for the contact form
- Add CAPTCHA to prevent spam
- Sanitize user inputs
- Use environment variables for sensitive data

## 🎨 Customization

### Changing Colors

Edit the CSS variables in `wwwroot/css/styles.css`:

```css
:root {
    --dark-aqua: #116466;
    --gold: #d9b44a;
    --charcoal: #2c2c2c;
    --gray: #cccccc;
}
```

### Updating Content

- **Company Information:** Edit `Pages/Index.cshtml`
- **Contact Details:** Update in `Pages/Shared/_Layout.cshtml` and `Pages/Index.cshtml`
- **Navigation Links:** Modify in `Pages/Shared/_Layout.cshtml`

### Adding New Sections

1. Add the HTML section in `Pages/Index.cshtml`
2. Add corresponding styles in `wwwroot/css/styles.css`
3. Update navigation links if needed

## 📱 Responsive Breakpoints

- **Desktop:** 1024px and above
- **Tablet:** 768px - 1023px
- **Mobile:** Below 768px

## 🐛 Troubleshooting

### Database Issues

If you encounter database errors:
1. Delete the `sevencrores.db` file
2. Restart the application (database will be recreated)

### Port Already in Use

If ports 5000/5001 are in use:
1. Edit `Properties/launchSettings.json`
2. Change the port numbers
3. Restart the application

### CSS/JS Not Loading

1. Clear browser cache
2. Run `dotnet clean` and `dotnet build`
3. Check browser console for errors

## 📧 Contact Form Testing

To test the contact form:
1. Navigate to the Contact section
2. Fill in all required fields
3. Submit the form
4. Check the database file for the new entry

## 🔄 Future Enhancements

- [ ] Email notifications for contact form submissions
- [ ] Admin panel for managing inquiries
- [ ] Image gallery for projects
- [ ] Video testimonials section
- [ ] Multi-language support
- [ ] Blog/News section
- [ ] Live chat integration
- [ ] Product configurator

## 📄 License

This project is proprietary software for SevenCrores Elevators.

## 👥 Support

For technical support or inquiries:
- Email: websupport@sevendal.com
- Phone: +91-9740461491

## 🙏 Acknowledgments

- Font Awesome for icons
- Google Fonts for typography
- ASP.NET Core team for the framework

---

**SevenCrores Elevators** - Taking You Higher Together
