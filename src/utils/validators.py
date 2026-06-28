"""Input validation utilities."""

__all__ = [
    "is_valid_email",
    "is_valid_url",
    "is_valid_ipv4",
    "is_strong_password",
    "is_valid_hex_color",
    "is_valid_date",
]

import re
from datetime import datetime


def is_valid_email(email: str) -> bool:
    """Validate email address format."""
    pattern = r"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
    return bool(re.match(pattern, email))


def is_valid_url(url: str) -> bool:
    """Validate URL format (http/https)."""
    pattern = (
        r"^https?://"
        r"([a-zA-Z0-9]([a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z]{2,}"
        r"(/[^\s]*)?$"
    )
    return bool(re.match(pattern, url))


def is_valid_ipv4(ip: str) -> bool:
    """Validate IPv4 address format."""
    parts = ip.split(".")
    if len(parts) != 4:
        return False
    for part in parts:
        if not part.isdigit():
            return False
        num = int(part)
        if num < 0 or num > 255:
            return False
        if len(part) > 1 and part[0] == "0":
            return False
    return True


def is_strong_password(password: str) -> bool:
    """Check if password meets strength requirements.

    Requirements:
    - At least 8 characters
    - Contains uppercase letter
    - Contains lowercase letter
    - Contains digit
    - Contains special character
    """
    if len(password) < 8:
        return False
    if not re.search(r"[A-Z]", password):
        return False
    if not re.search(r"[a-z]", password):
        return False
    if not re.search(r"\d", password):
        return False
    if not re.search(r"[!@#$%^&*(),.?\":{}|<>]", password):
        return False
    return True


def is_valid_hex_color(color: str) -> bool:
    """Validate hex color code (with or without #)."""
    pattern = r"^#?([0-9a-fA-F]{3}|[0-9a-fA-F]{6})$"
    return bool(re.match(pattern, color))


def is_valid_date(date_str: str, fmt: str = "%Y-%m-%d") -> bool:
    """Validate date string against a format."""
    try:
        datetime.strptime(date_str, fmt)
        return True
    except ValueError:
        return False
