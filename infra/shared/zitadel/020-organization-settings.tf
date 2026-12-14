resource "zitadel_login_policy" "default_org" {
  org_id = local.default_org_id

  user_login                    = true
  allow_external_idp            = false
  allow_register                = false
  force_mfa                     = false
  force_mfa_local_only          = false
  passwordless_type             = "PASSWORDLESS_TYPE_NOT_ALLOWED"
  hide_password_reset           = true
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

resource "zitadel_label_policy" "default_org" {
  org_id = local.default_org_id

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
