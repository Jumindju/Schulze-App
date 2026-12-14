resource "zitadel_project" "schulze_app" {
  org_id = local.default_org_id
  name   = "Schulze App"

  project_role_assertion = true
  has_project_check      = true
}

resource "zitadel_application_v2" "react_frontend" {
  org_id     = local.default_org_id
  project_id = zitadel_project.schulze_app.id
  name       = "React frontend"

  oidc {
    app_type          = "OIDC_APP_TYPE_USER_AGENT"
    access_token_type = "OIDC_TOKEN_TYPE_JWT"
    auth_method_type  = "OIDC_AUTH_METHOD_TYPE_NONE"
    access_token_role_assertion = false
    id_token_role_assertion = true
    id_token_userinfo_assertion = true
    dev_mode          = var.is_development

    grant_types = ["OIDC_GRANT_TYPE_AUTHORIZATION_CODE"]
    redirect_uris = [
      "${var.frontend_host}/auth/callback"
    ]
    post_logout_redirect_uris = [
      "${var.frontend_host}/auth/logout/callback"
    ]
    response_types = ["OIDC_RESPONSE_TYPE_CODE"]
  }
}