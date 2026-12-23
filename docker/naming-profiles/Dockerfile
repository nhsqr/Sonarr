# syntax=docker/dockerfile:1

# Runtime image only. CI publishes self-contained linux-musl builds into
# docker-context/<TARGETARCH>/ because lscr.io/linuxserver/sonarr:develop is Alpine.
FROM lscr.io/linuxserver/sonarr:develop

ARG TARGETARCH

COPY ${TARGETARCH}/ /tmp/sonarr-build/

RUN set -eux; \
    test -x /tmp/sonarr-build/Sonarr; \
    test -f /tmp/sonarr-build/UI/index.html; \
    cp /app/sonarr/bin/ffprobe /tmp/ffprobe; \
    rm -rf /app/sonarr/bin; \
    mkdir -p /app/sonarr/bin; \
    cp -a /tmp/sonarr-build/. /app/sonarr/bin/; \
    cp /tmp/ffprobe /app/sonarr/bin/ffprobe; \
    rm -rf /app/sonarr/bin/Sonarr.Update /tmp/sonarr-build /tmp/ffprobe; \
    chmod +x /app/sonarr/bin/Sonarr /app/sonarr/bin/ffprobe
