package jalau.cis.controllers;

import jalau.cis.dto.TokenRequestDTO;
import jalau.cis.dto.UsernameResponseDTO;
import jalau.cis.services.JwtService;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

@RestController
@RequestMapping("/api/token")
public class TokenController {

    private final JwtService jwtService;

    public TokenController(JwtService jwtService) {
        this.jwtService = jwtService;
    }

    @PostMapping("/username")
    public ResponseEntity<?> getUsernameFromToken(@RequestBody TokenRequestDTO tokenRequest) {
        try {
            String username = jwtService.extractUsername(tokenRequest.getToken());
            return ResponseEntity.ok(new UsernameResponseDTO(username));
        } catch (Exception e) {
            return ResponseEntity.badRequest().body("Token inválido: " + e.getMessage());
        }
    }
}
