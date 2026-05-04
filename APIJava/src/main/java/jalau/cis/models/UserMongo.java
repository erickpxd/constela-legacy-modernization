package jalau.cis.models;

import jakarta.persistence.*;
import lombok.AllArgsConstructor;
import lombok.Builder;
import lombok.Data;
import lombok.NoArgsConstructor;
import org.springframework.data.mongodb.core.mapping.Document;

@Data
@NoArgsConstructor
@AllArgsConstructor
@Builder
@Document(collection = "users")
public class UserMongo {

    @Id
    private String id;

    private String username;

    private String login;

    private String password;

    @Override
    public String toString() {
        return String.format("Id: [%s], Name: [%s], Login: [%s]", id, username, login);
    }

}
