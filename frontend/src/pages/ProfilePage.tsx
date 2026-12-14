import { Trans } from "@lingui/react/macro";
import { useAuth } from "@zitadel/react-auth";
import { useColorMode } from "../providers/ColorModeProvider";

export default function ProfilePage() {
  const auth = useAuth();
  const profile = auth.user?.profile;

  const { palette, setPalette, mode, setMode } = useColorMode();

  if (!profile) {
    return <p>No profile data available.</p>;
  }

  const roles =
    (profile["urn:zitadel:iam:org:project:roles"] as Record<string, unknown>) ||
    {};

  return (
    <div>
      <h2 className="text-2xl font-bold">
        <Trans>Profile</Trans>
      </h2>
      <label>
        <Trans>Palette</Trans>
        <select
          value={palette}
          onChange={(event) => {
            const value = event.currentTarget.value;
            if (value === "forest" || value === "purple") {
              setPalette(value);
            }
          }}
        >
          <option value="forest">
            <Trans>Forest</Trans>
          </option>
          <option value="purple">
            <Trans>Purple</Trans>
          </option>
        </select>
      </label>

      <label>
        <Trans>Appearance</Trans>
        <select
          value={mode}
          onChange={(event) => {
            const value = event.currentTarget.value;
            if (value === "system" || value === "light" || value === "dark") {
              setMode(value);
            }
          }}
        >
          <option value="system">
            <Trans>System</Trans>
          </option>
          <option value="light">
            <Trans>Light</Trans>
          </option>
          <option value="dark">
            <Trans>Dark</Trans>
          </option>
        </select>
      </label>
      <p>
        <strong>
          <Trans>First Name</Trans>:
        </strong>{" "}
        {profile.given_name}
      </p>
      <p>
        <strong>
          <Trans>Last Name</Trans>:
        </strong>{" "}
        {profile.family_name}
      </p>
      <p>
        <strong>
          <Trans>Email</Trans>:
        </strong>{" "}
        {profile.email}
      </p>
      <p>
        <strong>
          <Trans>Roles</Trans>:
        </strong>{" "}
        {Object.keys(roles).join(", ") || <Trans>None</Trans>}
      </p>
    </div>
  );
}
