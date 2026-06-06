# OtgulNotificationBot

## Configuration

The bot reads the Telegram token from the `BOT_TOKEN` environment variable.

For local development, create a `.env` file from the example:

```bash
cp .env.example .env
```

Then set your real token in `.env`.

For deployment, do not deploy `.env`. Configure `BOT_TOKEN` as an environment variable or secret in the hosting platform. If both are present, the existing environment variable takes precedence over the local `.env` value.

## Container

Build and run locally:

```bash
docker compose up -d --build
```

For local Docker runs, create `.env` from `.env.example` in the repository root. On OrangePi, the GitHub Actions workflow points Docker Compose to `/opt/otgul-notification-bot/.env`.

## Deploy to OrangePi from GitHub Pull Requests

Because the OrangePi has a gray IP, GitHub cannot connect to it directly. The supported setup is a GitHub Actions self-hosted runner installed on the OrangePi. The runner keeps an outbound connection to GitHub, receives jobs, builds the Docker image on the OrangePi, and restarts the container locally.

### One-time OrangePi setup

1. Install Docker and the Compose plugin on the OrangePi.
2. Add the runner user to the Docker group:

```bash
sudo usermod -aG docker $USER
```

Log out and log in again after this command.

3. Create the runtime environment file:

```bash
sudo mkdir -p /opt/otgul-notification-bot
sudo nano /opt/otgul-notification-bot/.env
```

Put the token into the file:

```bash
BOT_TOKEN=your-real-telegram-token
```

4. In GitHub, open repository settings and add a self-hosted runner:

`Settings -> Actions -> Runners -> New self-hosted runner`

Choose Linux ARM64 if your OrangePi OS is 64-bit ARM, then run GitHub's generated commands on the OrangePi.

5. Add the `orangepi` label to the runner. The workflow in this repository targets:

```yaml
runs-on:
  - self-hosted
  - orangepi
```

### Deploy from a pull request

The workflow is in `.github/workflows/deploy-orangepi.yml`.

To deploy a PR, add the `deploy-orangepi` label to it. New commits pushed to the same labeled PR redeploy automatically.

Manual deploy is also available from:

`Actions -> Deploy to OrangePi -> Run workflow`

### Security note

This workflow runs PR code on the OrangePi. It is restricted to PRs from the same repository, not forks, but you should still add the `deploy-orangepi` label only to branches you trust.
