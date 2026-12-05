export interface UserConsent {
  consented: boolean;
  latti: number | null;
  longi: number | null;
  errorMessage: string | null;
}

export function assertGeolocationCompliance(
  timeoutSeconds: number,
  maximumAge: number,
  highAccuracy = true,
): Promise<UserConsent> {
  return new Promise((resolve) => {
    navigator.geolocation.getCurrentPosition(
      ({ coords }) =>
        resolve({
          consented: true,
          latti: coords.latitude,
          longi: coords.longitude,
          errorMessage: null,
        }),
      (error) =>
        resolve({
          consented: error.code !== error.PERMISSION_DENIED,
          latti: null,
          longi: null,
          errorMessage: error.message,
        }),
      {
        enableHighAccuracy: highAccuracy,
        maximumAge: maximumAge * 1000,
        timeout: timeoutSeconds * 1000,
      },
    );
  });
}
