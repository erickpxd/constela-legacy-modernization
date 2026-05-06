package jalau.cis.dto;

public class UsernameResponseDTO {
    private String username;

    public UsernameResponseDTO(String username) {
        this.username = username;
    }

    public String getUsernameDTO() {
        return username;
    }
}