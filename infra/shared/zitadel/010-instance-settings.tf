resource "zitadel_instance_features" "default" {
  login_default_org = false

  login_v2 {
    required = true
  }

  permission_check_v2 = true
}

resource "zitadel_instance_restrictions" "default" {
  disallow_public_org_registration = true
  allowed_languages                = ["en", "de"]
}

resource "zitadel_default_security_settings" "default" {
  enable_impersonation = true
}

resource "zitadel_default_login_policy" "default" {
  user_login                    = true
  allow_external_idp            = true
  allow_register                = true
  force_mfa                     = false
  force_mfa_local_only          = false
  passwordless_type             = "PASSWORDLESS_TYPE_ALLOWED"
  hide_password_reset           = false
  password_check_lifetime       = "240h0m0s"
  external_login_check_lifetime = "240h0m0s"
  multi_factor_check_lifetime   = "24h0m0s"
  mfa_init_skip_lifetime        = "720h0m0s"
  second_factor_check_lifetime  = "24h0m0s"
  ignore_unknown_usernames      = true
  default_redirect_uri          = "${var.frontend_host}/auth/callback"
  idps                          = []
  allow_domain_discovery        = false
  disable_login_with_phone      = true
}

resource "zitadel_default_lockout_policy" "default" {
  max_password_attempts = "5"
}

resource "zitadel_default_label_policy" "default" {
  background_color       = "#f5fcec"
  background_color_dark  = "#2c3228"
  disable_watermark      = false
  font_color             = "#171d14"
  font_color_dark        = "#ecf3e3"
  hide_login_name_suffix = false
  primary_color          = "#046c00"
  primary_color_dark     = "#6adf55"
  warn_color             = "#ba1a1a"
  warn_color_dark        = "#ffdad6"
  set_active             = true
}
