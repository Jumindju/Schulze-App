import { Trans } from "@lingui/react/macro";
import { useAuth } from "@zitadel/react-auth";

export default function ProfilePage() {
  const auth = useAuth();
  const profile = auth.user?.profile;

  console.log("Auth user", auth.user);

  if (!profile) {
    return <p>No profile data available.</p>;
  }

  const roles =
    (profile["urn:zitadel:iam:org:project:roles"] as Record<string, unknown>) ||
    {};

  return (
    <div>
      <h2>
        <Trans>Profile</Trans>
      </h2>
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
          <Trans>Language</Trans>:
        </strong>{" "}
        {profile.locale}
      </p>
      <p>
        <strong>
          <Trans>Roles</Trans>:
        </strong>{" "}
        {Object.keys(roles).join(", ") || "None"}
      </p>
    </div>
  );
}
