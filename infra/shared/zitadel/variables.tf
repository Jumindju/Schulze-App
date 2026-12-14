variable "frontend_host" {
  type        = string
  description = "description"
}

variable "is_development" {
  type        = bool
  default     = false
  description = "Wether it is a development or a published setup"
}
