# Setup Zitadel

## Create a service account

- Go to _Users_ -> _Service Accounts_
- Click **New**
- Enter user name, name, description and choose access token typ _JWT_
- Click **Create**
- Add a key to the created user of type _JSON_
- Download the created key
- Store the key file under _infra/local/terraform/service_account_key.json_
  - **IMPORTANT:** Verify that the key is not checked into version control!

## Add terraform service account as instance admin

- Go to instance settings (Default settings on the top right)
  - If it shows _Organization_, simply click the button, then it switches to _Default settings_
- Add administrator by clicking the + in the top right
- Select the terraform service account
- Select the _Iam Owner_ role
- Click **Add**

## Set client id of application

Get the client id of the created application from the zitadel portal or the terraform output and set it in your frontend [.env file](../../../frontend/.env.example) for the local development!.
