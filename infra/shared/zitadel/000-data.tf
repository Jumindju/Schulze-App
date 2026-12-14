data "zitadel_organizations" "default_org" {
  is_default = true
}

locals {
  default_org_id = one(data.zitadel_organizations.default_org.ids)
}