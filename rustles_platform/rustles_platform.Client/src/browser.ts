import { assertGeolocationCompliance } from "./location/geolocation";
import { layoutRoom, disposeRoom } from "./room/layout";

declare global {
  interface Window {
    RustlesGeo: {
      assertGeolocationCompliance: typeof assertGeolocationCompliance;
    };
    RustlesChat: {
      layoutRoom: typeof layoutRoom;
      disposeRoom: typeof disposeRoom;
    };
  }
}

// Stable JS-interop boundary; internals remain normal, testable modules.
window.RustlesGeo = { assertGeolocationCompliance };
window.RustlesChat = { layoutRoom, disposeRoom };
