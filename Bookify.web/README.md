# Bookify.web

This folder contains web-specific static files that are served by the Bookify MVC application.

## Structure

```
Bookify.web/
└── Payment/
    ├── Success.html    # Payment success page
    └── Cancel.html     # Payment cancellation page
```

## Access

These files are served at:

- Success: `/Bookify.web/Payment/Success.html`
- Cancel: `/Bookify.web/Payment/Cancel.html`

## Configuration

Static file serving for this folder is configured in `Bookify/Program.cs` using a custom static file provider.

## Notes

These HTML files are legacy web pages. For future development, consider converting them to MVC views in `Bookify/Views/Payment/` for better integration with the MVC architecture.

