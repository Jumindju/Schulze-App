terraform {
  required_providers {
    zitadel = {
      source  = "zitadel/zitadel"
      version = "3.8.8"
    }
  }
}

provider "zitadel" {
  domain   = "localhost"
  insecure = true
  port     = 5300
  jwt_profile_file = "service_account_key.json"
}
