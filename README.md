# OtgulNotificationBot

## Configuration

The bot reads the Telegram token from the `BOT_TOKEN` environment variable.

For local development, create a `.env` file from the example:

```bash
cp .env.example .env
```

Then set your real token in `.env`.

For deployment, do not deploy `.env`. Configure `BOT_TOKEN` as an environment variable or secret in the hosting platform. If both are present, the existing environment variable takes precedence over the local `.env` value.
