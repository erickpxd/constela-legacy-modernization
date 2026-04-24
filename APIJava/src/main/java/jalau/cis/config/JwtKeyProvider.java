package jalau.cis.config;

import lombok.Getter;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Configuration;

import java.io.IOException;
import java.util.Objects;

@Getter
@Configuration
public class JwtKeyProvider {

    private final String jwtSecret;

    public JwtKeyProvider(@Value("${jwt.secret.file}") String filePath) throws IOException {
        this.jwtSecret = new String(Objects.requireNonNull(getClass().getClassLoader().getResourceAsStream(filePath)).readAllBytes()).trim();
    }

}
